using C112152346.CsvViewer.Core.Services;

namespace C112152346.CsvViewer.Core.Tests;

public sealed class CsvDataServiceTests
{
    [Fact]
    public void LoadReadsUtf8Csv()
    {
        var path = CreateCsv(
            "年,月,區別,陸軍人數,海軍艦艇兵人數,海軍陸戰隊人數,空軍人數,替代役人數,家屬代抽人數,法定代抽人數\n" +
            "113,1,松山,1,2,3,4,5,6,7\n");

        var records = new CsvDataService().Load(path);

        Assert.Single(records);
        Assert.Equal(113, records[0].Year);
        Assert.Equal("松山", records[0].District);
        Assert.Equal(28, records[0].GetCount(Models.CountCategory.All));
    }

    [Fact]
    public void LoadRejectsInvalidMonth()
    {
        var path = CreateCsv(
            "年,月,區別,陸軍人數,海軍艦艇兵人數,海軍陸戰隊人數,空軍人數,替代役人數,家屬代抽人數,法定代抽人數\n" +
            "113,13,松山,1,2,3,4,5,6,7\n");

        var exception = Assert.Throws<InvalidDataException>(
            () => new CsvDataService().Load(path));

        Assert.Contains("第 2 行", exception.Message);
    }

    private static string CreateCsv(string content)
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.csv");
        File.WriteAllText(path, content, new System.Text.UTF8Encoding(false));
        return path;
    }
}
