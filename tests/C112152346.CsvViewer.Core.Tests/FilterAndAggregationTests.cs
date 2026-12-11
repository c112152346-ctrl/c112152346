using C112152346.CsvViewer.Core.Models;
using C112152346.CsvViewer.Core.Services;

namespace C112152346.CsvViewer.Core.Tests;

public sealed class FilterAndAggregationTests
{
    private readonly CsvRecord[] _records =
    [
        new(113, 1, "松山", 1, 0, 0, 0, 0, 0, 0),
        new(113, 2, "松山", 2, 0, 0, 0, 0, 0, 0),
        new(113, 1, "信義", 10, 0, 0, 0, 0, 0, 0),
        new(114, 1, "松山", 5, 0, 0, 0, 0, 0, 0)
    ];

    [Fact]
    public void FilterUsesYearAndDistrict()
    {
        var results = new FilterService().Filter(
            _records,
            new FilterCriteria(113, "松山"));

        Assert.Equal(2, results.Count);
    }

    [Fact]
    public void AggregateAddsMonthsForYearAndDistrict()
    {
        var filtered = new FilterService().Filter(
            _records,
            new FilterCriteria(113, "松山"));

        var result = new AggregationService().Aggregate(
            filtered,
            CountCategory.Army);

        Assert.Single(result);
        Assert.Equal(3, result[0].Count);
    }

    [Fact]
    public void MapAggregationUsesTaipeiCityName()
    {
        var result = new MapAggregationService().Aggregate(
            _records,
            CountCategory.Army);

        Assert.Equal(18, result[MapAggregationService.TaipeiCityName]);
    }

    [Fact]
    public void MapAggregationReturnsNoValueWhenFilteredRecordsAreEmpty()
    {
        var result = new MapAggregationService().Aggregate(
            [],
            CountCategory.Army);

        Assert.Empty(result);
    }
}
