using SkiaSharp;

namespace InkOnPaper.Model;

public sealed class SvgRect : SvgElement
{
    public SKRect Rect { get; init; }
}