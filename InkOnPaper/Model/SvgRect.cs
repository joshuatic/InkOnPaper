namespace InkOnPaper.Model;

using SkiaSharp;

sealed class SvgRect : SvgElement
{
    public SKRect Rect;

    public override void Render(SKCanvas canvas)
    {
        canvas.Save();
        canvas.Concat(ref Transform);
        canvas.DrawRect(Rect, Fill);
        canvas.Restore();
    }
}