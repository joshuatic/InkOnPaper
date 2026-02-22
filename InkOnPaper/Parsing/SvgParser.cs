namespace InkOnPaper.Parsing;

using InkOnPaper.Model;
using SkiaSharp;
using System.Globalization;
using System.Xml.Linq;

static class SvgParser
{
    public static SvgGroup Parse(XElement svg)
    {
        var root = new SvgGroup();

        foreach (var el in svg.Elements())
        {
            switch (el.Name.LocalName)
            {
                case "rect":
                    root.Children.Add(ParseRect(el));
                    break;

                case "path":
                    root.Children.Add(ParsePath(el));
                    break;
            }
        }

        return root;
    }

    static SvgRect ParseRect(XElement el)
    {
        var rect = new SvgRect
        {
            Rect = new SKRect(
                Get(el, "x"),
                Get(el, "y"),
                Get(el, "x") + Get(el, "width"),
                Get(el, "y") + Get(el, "height")
            )
        };

        ApplyFill(el, rect);
        return rect;
    }

    static SvgPath ParsePath(XElement el)
    {
        var path = new SvgPath
        {
            Path = PathDataParser.Parse(el.Attribute("d")!.Value)
        };

        ApplyFill(el, path);
        return path;
    }

    static void ApplyFill(XElement el, SvgElement target)
    {
        var fill = el.Attribute("fill")?.Value;

        if (string.IsNullOrWhiteSpace(fill))
            return;

        if (TryParseColor(fill, out var color))
        {
            target.Fill.Color = color;
        }
    }

    static bool TryParseColor(string value, out SKColor color)
    {
        value = value.Trim();

        // Named colors (starter set)
        switch (value.ToLowerInvariant())
        {
            case "black": color = SKColors.Black; return true;
            case "white": color = SKColors.White; return true;
            case "red":   color = SKColors.Red;   return true;
        }

        // Hex colors: #RRGGBB
        if (value.StartsWith("#") && value.Length == 7)
        {
            if (uint.TryParse(value.Substring(1), NumberStyles.HexNumber,
                              CultureInfo.InvariantCulture, out var rgb))
            {
                color = new SKColor(
                    (byte)((rgb >> 16) & 0xFF),
                    (byte)((rgb >> 8) & 0xFF),
                    (byte)(rgb & 0xFF)
                );
                return true;
            }
        }

        color = default;
        return false;
    }

    static float Get(XElement el, string attr) =>
        float.Parse(el.Attribute(attr)?.Value ?? "0",
            CultureInfo.InvariantCulture);
}