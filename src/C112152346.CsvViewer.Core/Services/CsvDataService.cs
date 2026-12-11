using System.Globalization;
using System.Text;
using C112152346.CsvViewer.Core.Models;

namespace C112152346.CsvViewer.Core.Services;

public sealed class CsvDataService
{
    private static readonly string[] ExpectedHeaders =
    [
        "年",
        "月",
        "區別",
        "陸軍人數",
        "海軍艦艇兵人數",
        "海軍陸戰隊人數",
        "空軍人數",
        "替代役人數",
        "家屬代抽人數",
        "法定代抽人數"
    ];

    public IReadOnlyList<CsvRecord> Load(string csvPath)
    {
        if (!File.Exists(csvPath))
        {
            throw new FileNotFoundException("找不到 CSV 檔案。", csvPath);
        }

        using var stream = new FileStream(csvPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var reader = new StreamReader(stream, new UTF8Encoding(false, true));

        var headerLine = reader.ReadLine();
        if (headerLine is null)
        {
            throw new InvalidDataException("CSV 檔案為空。");
        }

        var headers = SplitCsvLine(headerLine);
        if (!headers.SequenceEqual(ExpectedHeaders))
        {
            throw new InvalidDataException(
                $"CSV 欄位格式不符。預期：{string.Join(",", ExpectedHeaders)}；實際：{string.Join(",", headers)}");
        }

        var records = new List<CsvRecord>();
        var lineNumber = 1;

        while (reader.ReadLine() is { } line)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            try
            {
                records.Add(ParseRecord(line));
            }
            catch (Exception exception) when (
                exception is FormatException or OverflowException or InvalidDataException)
            {
                throw new InvalidDataException($"CSV 第 {lineNumber} 行格式錯誤：{line}", exception);
            }
        }

        return records;
    }

    private static CsvRecord ParseRecord(string line)
    {
        var values = SplitCsvLine(line);
        if (values.Count != ExpectedHeaders.Length)
        {
            throw new InvalidDataException(
                $"欄位數量應為 {ExpectedHeaders.Length}，實際為 {values.Count}。");
        }

        var year = ParseInt(values[0], "年");
        var month = ParseInt(values[1], "月");
        var district = values[2].Trim();

        if (month is < 1 or > 12)
        {
            throw new InvalidDataException($"月份 {month} 超出 1–12 的範圍。");
        }

        if (string.IsNullOrWhiteSpace(district))
        {
            throw new InvalidDataException("區別不得為空。");
        }

        return new CsvRecord(
            year,
            month,
            district,
            ParseInt(values[3], "陸軍人數"),
            ParseInt(values[4], "海軍艦艇兵人數"),
            ParseInt(values[5], "海軍陸戰隊人數"),
            ParseInt(values[6], "空軍人數"),
            ParseInt(values[7], "替代役人數"),
            ParseInt(values[8], "家屬代抽人數"),
            ParseInt(values[9], "法定代抽人數"));
    }

    private static int ParseInt(string value, string fieldName)
    {
        if (!int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
        {
            throw new FormatException($"{fieldName} 必須是整數，但收到「{value}」。");
        }

        if (result < 0)
        {
            throw new InvalidDataException($"{fieldName} 不得為負數。");
        }

        return result;
    }

    private static List<string> SplitCsvLine(string line)
    {
        var values = new List<string>();
        var current = new StringBuilder();
        var quoted = false;

        for (var index = 0; index < line.Length; index++)
        {
            var character = line[index];
            if (character == '"')
            {
                if (quoted && index + 1 < line.Length && line[index + 1] == '"')
                {
                    current.Append('"');
                    index++;
                }
                else
                {
                    quoted = !quoted;
                }
            }
            else if (character == ',' && !quoted)
            {
                values.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(character);
            }
        }

        if (quoted)
        {
            throw new InvalidDataException("CSV 引號未成對。");
        }

        values.Add(current.ToString());
        return values;
    }
}
