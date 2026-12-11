using System.IO;
using System.Text.Json;
using System.Windows;
using C112152346.CsvViewer.App.Models;

namespace C112152346.CsvViewer.App.Services;

public sealed class GeoJsonCountyService
{
    public IReadOnlyList<CountyFeature> Load(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("找不到縣市地圖資料。", path);
        }

        using var document = JsonDocument.Parse(File.ReadAllText(path));
        var root = document.RootElement;

        if (root.GetProperty("type").GetString() != "FeatureCollection" ||
            !root.TryGetProperty("features", out var features))
        {
            throw new InvalidDataException("GeoJSON 根節點不是 FeatureCollection。");
        }

        var result = new List<CountyFeature>();
        foreach (var feature in features.EnumerateArray())
        {
            var name = feature.GetProperty("properties").GetProperty("name").GetString();
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidDataException("GeoJSON 有縣市名稱缺失。");
            }

            var geometry = feature.GetProperty("geometry");
            var geometryType = geometry.GetProperty("type").GetString();
            var coordinates = geometry.GetProperty("coordinates");
            var polygons = geometryType switch
            {
                "Polygon" => [ParsePolygon(coordinates)],
                "MultiPolygon" => ParseMultiPolygon(coordinates),
                _ => throw new InvalidDataException($"不支援的 GeoJSON 幾何類型：{geometryType}")
            };

            result.Add(new CountyFeature(name, polygons));
        }

        return result;
    }

    private static IReadOnlyList<CountyPolygon> ParseMultiPolygon(JsonElement coordinates)
    {
        var polygons = new List<CountyPolygon>();
        foreach (var polygon in coordinates.EnumerateArray())
        {
            polygons.Add(ParsePolygon(polygon));
        }

        return polygons;
    }

    private static CountyPolygon ParsePolygon(JsonElement coordinates)
    {
        var rings = new List<CountyRing>();
        foreach (var ring in coordinates.EnumerateArray())
        {
            var points = new List<Point>();
            foreach (var coordinate in ring.EnumerateArray())
            {
                if (coordinate.GetArrayLength() < 2)
                {
                    throw new InvalidDataException("GeoJSON 座標至少需要經度與緯度。");
                }

                points.Add(new Point(
                    coordinate[0].GetDouble(),
                    coordinate[1].GetDouble()));
            }

            if (points.Count < 3)
            {
                throw new InvalidDataException("GeoJSON 多邊形至少需要 3 個座標。");
            }

            rings.Add(new CountyRing(points));
        }

        return new CountyPolygon(rings);
    }
}
