using C112152346.CsvViewer.Core.Models;

namespace C112152346.CsvViewer.Core.Services;

public sealed class AggregationService
{
    public IReadOnlyList<AnnualSummary> Aggregate(
        IEnumerable<CsvRecord> records,
        CountCategory category)
    {
        ArgumentNullException.ThrowIfNull(records);

        return records
            .GroupBy(record => (record.Year, record.District))
            .Select(group => new AnnualSummary(
                group.Key.Year,
                group.Key.District,
                category,
                group.Sum(record => record.GetCount(category))))
            .OrderBy(summary => summary.Year)
            .ThenBy(summary => summary.District, StringComparer.Ordinal)
            .ToList();
    }
}
