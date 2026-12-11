namespace C112152346.CsvViewer.Core.Models;

public sealed record AnnualSummary(
    int Year,
    string District,
    CountCategory Category,
    int Count);
