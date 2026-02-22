using SkiaSharp;

namespace InkOnPaper;

public static class RenderTest
{
    public static void Run()
    {
        using var surface = SKSurface.Create(new SKImageInfo(128, 128));
        var canvas = surface.Canvas;

        canvas.Clear(SKColors.White);

        using var paint = new SKPaint { Color = SKColors.Black };
        canvas.DrawRect(16, 16, 96, 96, paint);
    }
}