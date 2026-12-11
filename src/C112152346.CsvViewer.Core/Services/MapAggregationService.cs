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

        var recordList = records.ToList();
        if (recordList.Count == 0)
        {
            return new Dictionary<string, int>();
        }

        return new Dictionary<string, int>
        {
            [TaipeiCityName] = recordList.Sum(record => record.GetCount(category))
        };
    }
}
