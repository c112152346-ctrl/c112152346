using C112152346.CsvViewer.Core.Models;

namespace C112152346.CsvViewer.Core.Services;

public sealed class MapAggregationService
{
    public const string TaipeiCityName = "台北市";

    public IReadOnlyDictionary<string, int> Aggregate(
        IEnumerable<CsvRecord> records,
        CountCategory category)
    {
        ArgumentNullException.ThrowIfNull(records);

        return new Dictionary<string, int>
        {
            [TaipeiCityName] = records.Sum(record => record.GetCount(category))
        };
    }
}
