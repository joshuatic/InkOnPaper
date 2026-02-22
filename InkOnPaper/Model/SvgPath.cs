namespace InkOnPaper.Model;

using SkiaSharp;

sealed class SvgPath : SvgElement
{
    public SKPath Path = new();

    public override void Render(SKCanvas canvas)
    {
        canvas.Save();
        canvas.Concat(ref Transform);
        canvas.DrawPath(Path, Fill);
        canvas.Restore();
    }
}