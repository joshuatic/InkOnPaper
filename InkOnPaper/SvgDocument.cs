namespace InkOnPaper;

using Model;
using Parsing;
using Rendering;
using SkiaSharp;
using System.Xml.Linq;

public sealed class SvgDocument
{
    SvgGroup Root;
    int Width, Height;

    private SvgDocument(SvgGroup root, int w, int h)
    {
        Root = root;
        Width = w;
        Height = h;
    }

    public static SvgDocument Load(Stream stream)
    {
        var doc = XDocument.Load(stream);
        var svg = doc.Root!;

        int w = (int)float.Parse(svg.Attribute("width")?.Value ?? "256");
        int h = (int)float.Parse(svg.Attribute("height")?.Value ?? "256");

        var root = SvgParser.Parse(svg);
        return new SvgDocument(root, w, h);
    }

    public void SavePng(string path)
    {
        using var image = SkiaSvgRenderer.Render(Root, Width, Height);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        using var fs = File.OpenWrite(path);
        data.SaveTo(fs);
    }
}