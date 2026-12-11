namespace C112152346.CsvViewer.App.Models;

public sealed record CsvDisplayRow(
    int Year,
    int Month,
    string District,
    string CategoryName,
    int Count);
