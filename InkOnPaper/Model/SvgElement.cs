using SkiaSharp;

namespace InkOnPaper.Model;

public abstract class SvgElement
{
    // null = fill="none"
    public SKColor? Fill { get; init; }
}