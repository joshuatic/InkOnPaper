using Avalonia.Controls;
using Avalonia.Media.Imaging;
using InkOnPaper;
using System.IO;

namespace IconRenderer.Avalonia.Views;

public partial class MainWindow : Window
{
    private SvgDocument? _svg;

    public MainWindow()
    {
        InitializeComponent();

        SizeSlider.PropertyChanged += (_, _) =>
        {
            int size = (int)SizeSlider.Value;
            SizeLabel.Text = $"Size: {size}px";
            RenderPreview(size);
        };

        if (File.Exists("test.svg"))
        {
            _svg = SvgDocument.Load(File.OpenRead("test.svg"));
            RenderPreview((int)SizeSlider.Value);
        }
    }

    private void RenderPreview(int size)
    {
        if (_svg == null) return;

        using var ms = new MemoryStream();
        _svg.RenderToPng(ms, size, size);
        ms.Position = 0;

        PreviewImage.Source = new Bitmap(ms);
    }
}