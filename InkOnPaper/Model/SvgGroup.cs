namespace InkOnPaper.Model;

public sealed class SvgGroup : SvgElement
{
    public List<SvgElement> Children { get; } = new();
}