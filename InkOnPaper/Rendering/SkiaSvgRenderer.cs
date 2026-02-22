using SkiaSharp;
using InkOnPaper.Model;

namespace InkOnPaper.Rendering;

public static class SkiaSvgRenderer
{
    public static void Render(SvgGroup root, SKCanvas canvas)
    {
        canvas.Clear(SKColors.Transparent);

        using var paint = new SKPaint
        {
            IsAntialias = true,
            Style = SKPaintStyle.Fill
        };

        foreach (var child in root.Children)
        {
            switch (child)
            {
                case SvgRect r when r.Fill.HasValue:
                    paint.Color = r.Fill.Value;
                    canvas.DrawRect(r.Rect, paint);
                    break;

                case SvgPath p:
                    paint.Color = SKColors.Black; // temp default
                    canvas.DrawPath(p.Path, paint);
                    break;
            }
        }
    }
}