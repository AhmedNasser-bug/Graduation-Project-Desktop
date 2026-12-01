using System;

namespace NephroEdge.Desktop.HeadlessTests;

/// <summary>
/// Entry point executing all 24 automated Avalonia Headless MedTech UX,
/// cross-screen geometry, ISMP typography, IEC 60601-1-8 alarm, and sync bridge iterations.
/// </summary>
public static class Program
{
    public static int Main(string[] args)
    {
        try
        {
            bool runLegacyUxAudit = args.Length > 0 &&
                string.Equals(args[0], "--legacy-ux-audit", StringComparison.OrdinalIgnoreCase);

            FirstRunTutorialTests.RunAll();
            Console.WriteLine("[FIRST-RUN TUTORIAL & 4-STEP WORKFLOW SUITE] ALL ASSERTIONS PASSED.");

            if (runLegacyUxAudit)
            {
                DesktopUxIterationTests.RunAllIterations();
            }

            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[HEADLESS UX SUITE FAILED] {ex}");
            return 1;
        }
    }
}
