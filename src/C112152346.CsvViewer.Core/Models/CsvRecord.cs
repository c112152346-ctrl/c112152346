namespace C112152346.CsvViewer.Core.Models;

public sealed record CsvRecord(
    int Year,
    int Month,
    string District,
    int Army,
    int NavyVessel,
    int NavyMarine,
    int AirForce,
    int AlternativeService,
    int FamilySubstitute,
    int LegalSubstitute)
{
    public int GetCount(CountCategory category) => category switch
    {
        CountCategory.All => Army + NavyVessel + NavyMarine + AirForce +
                             AlternativeService + FamilySubstitute + LegalSubstitute,
        CountCategory.Army => Army,
        CountCategory.NavyVessel => NavyVessel,
        CountCategory.NavyMarine => NavyMarine,
        CountCategory.AirForce => AirForce,
        CountCategory.AlternativeService => AlternativeService,
        CountCategory.FamilySubstitute => FamilySubstitute,
        CountCategory.LegalSubstitute => LegalSubstitute,
        _ => throw new ArgumentOutOfRangeException(nameof(category), category, "未知的統計類別。")
    };
}
