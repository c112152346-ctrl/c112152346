using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using C112152346.CsvViewer.App.Models;
using C112152346.CsvViewer.App.Services;
using ShapePath = System.Windows.Shapes.Path;

namespace C112152346.CsvViewer.App.Controls;

public partial class TaiwanMapControl : UserControl
{
    private readonly GeoJsonCountyService _countyService = new();
    private IReadOnlyList<CountyFeature> _features = [];

    public static readonly DependencyProperty CountyValuesProperty =
        DependencyProperty.Register(
            nameof(CountyValues),
            typeof(IReadOnlyDictionary<string, int>),
            typeof(TaiwanMapControl),
            new PropertyMetadata(null, OnCountyValuesChanged));

    public TaiwanMapControl()
    {
        InitializeComponent();
        SizeChanged += (_, _) => Render();
        LoadFeatures();
    }

    public IReadOnlyDictionary<string, int>? CountyValues
    {
        get => (IReadOnlyDictionary<string, int>?)GetValue(CountyValuesProperty);
        set => SetValue(CountyValuesProperty, value);
    }

    private static void OnCountyValuesChanged(
        DependencyObject dependencyObject,
        DependencyPropertyChangedEventArgs eventArgs)
    {
        if (dependencyObject is TaiwanMapControl control)
        {
            control.Render();
        }
    }

    private void LoadFeatures()
    {
        try
        {
            var path = Path.Combine(
                AppContext.BaseDirectory,
                "Resources",
                "twCounty2010.geo.json");
            _features = _countyService.Load(path);
            ErrorText.Visibility = Visibility.Collapsed;
            Render();
        }
        catch (FileNotFoundException exception)
        {
            ShowError(exception.Message);
        }
        catch (IOException exception)
        {
            ShowError($"讀取地圖資料失敗：{exception.Message}");
        }
        catch (JsonException exception)
        {
            ShowError($"地圖資料格式錯誤：{exception.Message}");
        }
        catch (InvalidDataException exception)
        {
            ShowError($"地圖資料格式錯誤：{exception.Message}");
        }
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorText.Visibility = Visibility.Visible;
    }

    private void Render()
    {
        MapCanvas.Children.Clear();
        if (_features.Count == 0 || ActualWidth <= 0 || ActualHeight <= 0)
        {
            return;
        }

        var allPoints = _features
            .SelectMany(feature => feature.Polygons)
            .SelectMany(polygon => polygon.Rings)
            .SelectMany(ring => ring.Points)
            .ToList();

        var minLongitude = allPoints.Min(point => point.X);
        var maxLongitude = allPoints.Max(point => point.X);
        var minLatitude = allPoints.Min(point => point.Y);
        var maxLatitude = allPoints.Max(point => point.Y);
        const double padding = 24;
        var usableWidth = Math.Max(1, ActualWidth - (padding * 2));
        var usableHeight = Math.Max(1, ActualHeight - (padding * 2));
        var scale = Math.Min(
            usableWidth / (maxLongitude - minLongitude),
            usableHeight / (maxLatitude - minLatitude));

        Point Transform(Point point)
        {
            return new Point(
                padding + ((point.X - minLongitude) * scale),
                padding + ((maxLatitude - point.Y) * scale));
        }

        foreach (var feature in _features)
        {
            var geometry = new PathGeometry
            {
                FillRule = FillRule.EvenOdd
            };

            foreach (var polygon in feature.Polygons)
            {
                foreach (var ring in polygon.Rings)
                {
                    var figure = new PathFigure
                    {
                        StartPoint = Transform(ring.Points[0]),
                        IsClosed = true,
                        IsFilled = true
                    };
                    figure.Segments.Add(new PolyLineSegment(
                        ring.Points.Skip(1).Select(Transform).ToList(),
                        true));
                    geometry.Figures.Add(figure);
                }
            }

            var count = 0;
            var hasValue = CountyValues?.TryGetValue(feature.Name, out count) == true;
            var path = new ShapePath
            {
                Data = geometry,
                Fill = hasValue
                    ? CreateColorScale(count)
                    : new SolidColorBrush(Color.FromRgb(224, 224, 224)),
                Stroke = Brushes.White,
                StrokeThickness = 1,
                ToolTip = hasValue
                    ? $"{feature.Name}：{count:N0} 人"
                    : $"{feature.Name}：無資料"
            };
            MapCanvas.Children.Add(path);

            if (hasValue)
            {
                AddLabel(feature, Transform, count);
            }
        }
    }

    private void AddLabel(CountyFeature feature, Func<Point, Point> transform, int count)
    {
        var points = feature.Polygons
            .SelectMany(polygon => polygon.Rings)
            .SelectMany(ring => ring.Points)
            .ToList();
        var center = transform(new Point(
            points.Average(point => point.X),
            points.Average(point => point.Y)));

        var label = new TextBlock
        {
            Text = $"{feature.Name}\n{count:N0} 人",
            FontWeight = FontWeights.SemiBold,
            FontSize = 12,
            Foreground = Brushes.Black,
            Background = new SolidColorBrush(Color.FromArgb(210, 255, 255, 255)),
            Padding = new Thickness(4),
            TextAlignment = TextAlignment.Center,
            IsHitTestVisible = false
        };
        Canvas.SetLeft(label, center.X - 34);
        Canvas.SetTop(label, center.Y - 24);
        MapCanvas.Children.Add(label);
    }

    private static Brush CreateColorScale(int count)
    {
        var intensity = Math.Min(1d, count / 1000d);
        var red = (byte)(255 - (intensity * 90));
        var green = (byte)(245 - (intensity * 180));
        var blue = (byte)(235 - (intensity * 130));
        return new SolidColorBrush(Color.FromRgb(red, green, blue));
    }
}
