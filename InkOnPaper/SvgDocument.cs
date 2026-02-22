namespace InkOnPaper;

using Model;
using Rendering;
using SkiaSharp;
using System.Xml.Linq;

public sealed class SvgDocument
{
    public SvgGroup Root { get; }

    public SKRect? ViewBox { get; set; }

    public float Width { get; set; } = 100;
    public float Height { get; set; } = 100;

    public SvgDocument(SvgGroup root)
    {
        Root = root;
    }

    public static SvgDocument Load(Stream stream)
    {
        var svg = XElement.Load(stream);
        return Parsing.SvgParser.ParseDocument(svg);
    }

    public byte[] RenderToBytes(int width, int height)
    {
        using var ms = new MemoryStream();
        RenderToPng(ms, width, height);
        return ms.ToArray();
    }

    public void RenderToPng(string path, int width, int height)
    {
        using var fs = File.OpenWrite(path);
        RenderToPng(fs, width, height);
    }

    public void RenderToPng(Stream output, int width, int height)
    {
        using var surface = SKSurface.Create(
            new SKImageInfo(width, height));

        SkiaSvgRenderer.Render(
            Root,
            surface.Canvas
        );

        using var image = surface.Snapshot();
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);

        data.SaveTo(output);
    }
}