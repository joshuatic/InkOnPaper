using SkiaSharp;

namespace InkOnPaper.Model;

public sealed class SvgPath : SvgElement
{
    public SKPath Path { get; init; } = new();
}