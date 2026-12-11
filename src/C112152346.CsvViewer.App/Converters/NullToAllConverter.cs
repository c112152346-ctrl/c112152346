using System.Globalization;
using System.Windows.Data;

namespace C112152346.CsvViewer.App.Converters;

public sealed class NullToAllConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is null ? "全部" : value;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
