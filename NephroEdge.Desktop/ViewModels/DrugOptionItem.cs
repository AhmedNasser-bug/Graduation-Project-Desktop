namespace NephroEdge.Desktop.ViewModels;

/// <summary>
/// Human-readable medication option mapping plain clinical drug names
/// to underlying RxNorm CUI codes so clinicians never memorize numeric codes.
/// </summary>
public sealed record DrugOptionItem(
    string RxNormCui,
    string DisplayName,
    string RoleSummary)
{
    public string FullLabel => $"{DisplayName} — {RoleSummary}";
    public override string ToString() => DisplayName;
}
