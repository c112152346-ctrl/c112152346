using C112152346.CsvViewer.Core.Models;

namespace C112152346.CsvViewer.Core.Services;

public sealed class FilterService
{
    public IReadOnlyList<CsvRecord> Filter(
        IEnumerable<CsvRecord> records,
        FilterCriteria criteria)
    {
        ArgumentNullException.ThrowIfNull(records);
        ArgumentNullException.ThrowIfNull(criteria);

        return records
            .Where(record => criteria.Year is null || record.Year == criteria.Year)
            .Where(record => criteria.District is null ||
                             string.Equals(record.District, criteria.District, StringComparison.Ordinal))
            .ToList();
    }
}
