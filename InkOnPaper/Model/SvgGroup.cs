namespace InkOnPaper.Model;

using SkiaSharp;

sealed class SvgGroup : SvgElement
{
    public List<SvgElement> Children = [];

    public override void Render(SKCanvas canvas)
    {
        canvas.Save();
        canvas.Concat(ref Transform);

        foreach (var child in Children)
            child.Render(canvas);

        canvas.Restore();
    }
}