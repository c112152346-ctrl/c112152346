using System.Windows;

namespace C112152346.CsvViewer.App.Models;

public sealed record CountyFeature(
    string Name,
    IReadOnlyList<CountyPolygon> Polygons);

public sealed record CountyPolygon(
    IReadOnlyList<CountyRing> Rings);

public sealed record CountyRing(
    IReadOnlyList<Point> Points);
