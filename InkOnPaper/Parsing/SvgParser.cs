namespace InkOnPaper.Parsing;

using InkOnPaper.Model;
using SkiaSharp;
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
        return new SvgRect
        {
            Rect = new SKRect(
                Get(el, "x"),
                Get(el, "y"),
                Get(el, "x") + Get(el, "width"),
                Get(el, "y") + Get(el, "height")
            )
        };
    }

    static SvgPath ParsePath(XElement el)
    {
        return new SvgPath
        {
            Path = PathDataParser.Parse(el.Attribute("d")!.Value)
        };
    }

    static float Get(XElement el, string attr) =>
        float.Parse(el.Attribute(attr)?.Value ?? "0",
            System.Globalization.CultureInfo.InvariantCulture);
}