namespace InkOnPaper.Rendering;

using InkOnPaper.Model;
using SkiaSharp;

static class SkiaSvgRenderer
{
    public static SKImage Render(SvgGroup root, int width, int height)
    {
        using var surface = SKSurface.Create(new SKImageInfo(width, height));
        var canvas = surface.Canvas;

        canvas.Clear(SKColors.Transparent);
        root.Render(canvas);

        return surface.Snapshot();
    }
}