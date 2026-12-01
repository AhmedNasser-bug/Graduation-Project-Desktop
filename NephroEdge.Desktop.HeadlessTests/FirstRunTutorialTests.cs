using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using Avalonia.Headless;
using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using NephroEdge.Desktop.Bootstrap;
using NephroEdge.Desktop.Infrastructure;
using NephroEdge.Desktop.ViewModels;
using Persistence_Unit.Interfaces;
using Services_Unit.SyncBridge;

namespace NephroEdge.Desktop.HeadlessTests;

/// <summary>
/// Deterministic Avalonia Headless tests verifying:
/// 1) Default workspace boots empty of Mendeley demo data (0 patients).
/// 2) First-run 4-step guided tutorial auto-launches on Step 1.
/// 3) Core tasks 1 -> 4 persist to real 3NF SQLite and execute live ML risk + drug checks.
/// 4) Explanation clutter remains collapsed by default and opens strictly on demand.
/// </summary>
public static class FirstRunTutorialTests
{
    public static void RunAll()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "NephroGuard_TutTest_" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(tempDir);
        int port = GetFreePort();

        try
        {
            using var session = HeadlessUnitTestSession.StartNew(typeof(TestAppBuilder));
            session.Dispatch(() =>
            {
                using var bootstrap = new ClinicWorkspaceBootstrap(
                    workspaceDirectory: tempDir,
                    startSyncHost: true,
                    syncHostOptions: new LocalSyncHostOptions(
                        Port: port,
                        BindMode: LocalSyncBindMode.LocalhostAdbOnly,
                        DefaultSessionDate: ClinicWorkspaceBootstrap.DefaultShiftDate,
                        DefaultShiftNumber: ClinicWorkspaceBootstrap.DefaultShiftNumber));

                using (var scope = bootstrap.ScopeFactory.CreateScope())
                {
                    int patientCount = scope.ServiceProvider.GetRequiredService<IPatientRepository>().GetTotalPatientCount();
                    Assert(patientCount == 0, $"Default startup must contain 0 patients (no Mendeley seed), got {patientCount}.");
                    Assert(bootstrap.InitialSeedReport is null, "InitialSeedReport must be null when Mendeley seeding is disabled.");
                }

                using var mainVm = new MainWindowViewModel(
                    bootstrap.ScopeFactory,
                    () => bootstrap.SyncHost,
                    bootstrap.RestartSyncHostAsync);

                var window = new MainWindow { DataContext = mainVm, Width = 1366, Height = 820 };
                string? shotsDir = Environment.GetEnvironmentVariable("NEPHROEDGE_TUTORIAL_SHOTS_DIR");
                if (!string.IsNullOrWhiteSpace(shotsDir))
                    Directory.CreateDirectory(shotsDir);

                void SaveShot(string name)
                {
                    if (string.IsNullOrWhiteSpace(shotsDir)) return;
                    Pump(window);
                    using var frame = window.CaptureRenderedFrame();
                    if (frame is not null && frame.PixelSize.Width > 0)
                        frame.Save(Path.Combine(shotsDir, name));
                }

                try
                {
                    window.Show();
                    Pump(window);

                    // First-run state
                    Assert(mainVm.TutorialVm.IsVisible, "First-run tutorial must auto-open on an empty database.");
                    Assert(mainVm.TutorialVm.CurrentStep == 1, "Tutorial must start on Step 1.");
                    Assert(mainVm.ActiveTab == WorkspaceTab.PatientIntake, "Initial active tab must be Step 1 (PatientIntake).");
                    Assert(mainVm.PatientIntakeVm.HasNoPatients, "Empty state must display when 0 patients exist.");
                    SaveShot("tut_00_empty.png");

                    // Step 1: Add patient & initial lab reports
                    mainVm.PatientIntakeVm.FillSamplePatientCommand.Execute(null);
                    SaveShot("tut_01_filled_unsaved.png");
                    mainVm.PatientIntakeVm.SavePatientCommand.Execute(null);
                    Pump(window);
                    Assert(mainVm.PatientIntakeVm.StoredPatients.Count == 1, "Patient #1 must persist to SQLite.");
                    Assert(mainVm.TutorialVm.Step1Completed, "Step 1 must mark completed.");
                    SaveShot("tut_02_saved.png");

                    // Step 2: Analysis Dashboard
                    mainVm.TutorialVm.NextStepCommand.Execute(null);
                    Pump(window);
                    Assert(mainVm.ActiveTab == WorkspaceTab.PatientAnalytics, "Step 2 must open Analysis Dashboard.");
                    Assert(mainVm.AnalyticsVm.LabTrends.Count >= 2, "Patient #1 blood trends must load.");
                    SaveShot("tut_03_analysis.png");

                    // Step 3: Machine Settings
                    mainVm.TutorialVm.NextStepCommand.Execute(null);
                    Pump(window);
                    Assert(mainVm.ActiveTab == WorkspaceTab.MachineSettings, "Step 3 must open Machine Settings.");
                    SaveShot("tut_04_machine_before.png");
                    mainVm.SafetyRxVm.FillStandardDefaultsCommand.Execute(null);
                    SaveShot("tut_05_machine_filled.png");
                    mainVm.SafetyRxVm.SignPrescriptionCommand.Execute(null);
                    Pump(window);
                    Assert(mainVm.TutorialVm.Step3Completed, "Step 3 must mark completed after saving machine settings.");
                    SaveShot("tut_06_machine_saved.png");

                    // Step 4: Prescribe & ML Risk (explanations hidden until asked)
                    mainVm.TutorialVm.NextStepCommand.Execute(null);
                    Pump(window);
                    Assert(mainVm.ActiveTab == WorkspaceTab.PrescribeRisk, "Step 4 must open Prescribe & ML Risk.");
                    Assert(!mainVm.SafetyRxVm.IsExplanationExpanded, "Explanations must start hidden by default.");

                    mainVm.SafetyRxVm.SelectedDrugOption = mainVm.SafetyRxVm.DrugOptions.First(d => d.RxNormCui == "67108");
                    mainVm.SafetyRxVm.EstimatedCrClText = "10";
                    SaveShot("tut_07_prescribe_before.png");
                    mainVm.SafetyRxVm.PrescribeAndCheckCommand.Execute(null);
                    Pump(window);
                    Assert(mainVm.SafetyRxVm.HasAdeConflicts, "Enoxaparin at CrCl 10 must be flagged.");
                    Assert(!mainVm.SafetyRxVm.IsExplanationExpanded, "Explanations must remain hidden until explicitly clicked.");
                    SaveShot("tut_08_prescribe_blocked.png");

                    mainVm.SafetyRxVm.ToggleExplanationCommand.Execute(null);
                    Pump(window);
                    Assert(mainVm.SafetyRxVm.IsExplanationExpanded, "Explanations must open on demand.");
                    SaveShot("tut_09_prescribe_expanded.png");

                    // Cross-viewport responsive render integrity check (1366x820 and compact 1024x700)
                    foreach (var (vw, vh) in new[] { (1366, 820), (1024, 700) })
                    {
                        window.Width = vw;
                        window.Height = vh;
                        foreach (var tab in new[]
                        {
                            WorkspaceTab.PatientIntake,
                            WorkspaceTab.PatientAnalytics,
                            WorkspaceTab.MachineSettings,
                            WorkspaceTab.PrescribeRisk
                        })
                        {
                            mainVm.ActiveTab = tab;
                            Pump(window);
                            using var rendered = window.CaptureRenderedFrame();
                            Assert(rendered is not null && rendered.PixelSize.Width >= vw && rendered.PixelSize.Height >= vh,
                                $"Viewport {vw}x{vh} failed to render {tab} cleanly.");
                        }
                    }
                }
                finally
                {
                    window.Close();
                }
            }, default).GetAwaiter().GetResult();
        }
        finally
        {
            try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true); } catch { }
        }
    }

    private static void Pump(Avalonia.Controls.Window w)
    {
        Dispatcher.UIThread.RunJobs();
        w.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    private static int GetFreePort()
    {
        var l = new TcpListener(IPAddress.Loopback, 0);
        l.Start();
        int p = ((IPEndPoint)l.LocalEndpoint).Port;
        l.Stop();
        return p;
    }

    private static void Assert(bool cond, string message)
    {
        if (!cond) throw new InvalidOperationException($"[FIRST-RUN TUTORIAL TEST FAILED] {message}");
    }
}
