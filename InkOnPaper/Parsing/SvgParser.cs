namespace InkOnPaper.Parsing;

using Model;
using System.Xml.Linq;
using System.Globalization;
using SkiaSharp;

public static class SvgParser
{
    public static SvgDocument ParseDocument(XElement svg)
    {
        var root = Parse(svg);
        return new SvgDocument(root);
    }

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
        return new SvgRect
        {
            Rect = new SKRect(
                Get(el, "x"),
                Get(el, "y"),
                Get(el, "x") + Get(el, "width"),
                Get(el, "y") + Get(el, "height")
            ),
            Fill = ParseFill(el.Attribute("fill")?.Value)
        };
    }
    
    static SvgPath ParsePath(XElement el)
    {
        return new SvgPath
        {
            Path = PathDataParser.Parse(el.Attribute("d")!.Value),
            Fill = ParseFill(el.Attribute("fill")?.Value)
        };
    }
    
    private static float Get(XElement el, string attr) =>
        float.Parse(
            el.Attribute(attr)?.Value ?? "0",
            System.Globalization.CultureInfo.InvariantCulture);
    
    static SKColor? ParseFill(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value == "none")
            return null;

        value = value.Trim();

        // #RGB, #RRGGBB, #AARRGGBB
        if (value.StartsWith("#"))
        {
            var hex = value[1..];

            if (hex.Length == 3) // #RGB
            {
                hex = string.Concat(
                    hex[0], hex[0],
                    hex[1], hex[1],
                    hex[2], hex[2]
                );
            }

            if (hex.Length == 6)
                hex = "FF" + hex;

            if (uint.TryParse(hex, NumberStyles.HexNumber, null, out var argb))
            {
                return new SKColor(
                    (byte)((argb >> 16) & 0xFF),
                    (byte)((argb >> 8) & 0xFF),
                    (byte)(argb & 0xFF),
                    (byte)((argb >> 24) & 0xFF)
                );
            }
        }

        // rgb() / rgba()
        if (value.StartsWith("rgb"))
        {
            var nums = value
                .TrimEnd(')')
                .Split('(')[1]
                .Split(',');

            byte r = byte.Parse(nums[0]);
            byte g = byte.Parse(nums[1]);
            byte b = byte.Parse(nums[2]);
            byte a = nums.Length == 4
                ? (byte)(float.Parse(nums[3], CultureInfo.InvariantCulture) * 255)
                : (byte)255;

            return new SKColor(r, g, b, a);
        }

        // named colors (minimal set for now)
        return value.ToLowerInvariant() switch
        {
            "white" => SKColors.White,
            "black" => SKColors.Black,
            "red"   => SKColors.Red,
            "green" => SKColors.Green,
            "blue"  => SKColors.Blue,
            _ => SKColors.Black
        };
    }
}