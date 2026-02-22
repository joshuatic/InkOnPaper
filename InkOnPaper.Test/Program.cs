using InkOnPaper;

var baseDir = AppContext.BaseDirectory;
var svgPath = Path.Combine(baseDir, "test.svg");

using var fs = File.OpenRead(svgPath);
var doc = SvgDocument.Load(fs);
doc.SavePng(Path.Combine(baseDir, "out.png"));

Console.WriteLine("Rendered SVG to out.png");