namespace InkOnPaper.Model;

using SkiaSharp;

abstract class SvgElement
{
    public SKMatrix Transform = SKMatrix.Identity;
    public SKPaint Fill = new() { Color = SKColors.Black };

    public abstract void Render(SKCanvas canvas);
}