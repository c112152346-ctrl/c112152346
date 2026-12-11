namespace C112152346.CsvViewer.Core.Models;

public sealed record FilterCriteria(
    int? Year = null,
    string? District = null,
    CountCategory Category = CountCategory.All);
