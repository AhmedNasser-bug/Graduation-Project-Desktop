namespace NephroEdge.Desktop.Infrastructure;

/// <summary>
/// Primary workspaces inside the NephroGuard Doctor Desktop shell,
/// organized around the 4 core clinical tasks plus optional secondary views.
/// </summary>
public enum WorkspaceTab
{
    PatientIntake = 0,
    PatientAnalytics = 1,
    MachineSettings = 2,
    PrescribeRisk = 3,
    ShiftGrid = 4,
    SafetyRxWorkbench = 5,
    SyncMonitor = 6
}
