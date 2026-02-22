# Example: Rendering Icons with InkOnPaper

This example demonstrates how to use InkOnPaper to rasterize an SVG icon
into PNG files at multiple resolutions.

## Steps

1. Place an SVG file named `icon.svg` next to the executable
2. Run the app
3. PNG icons will be generated in the `out/` directory

## Code

```csharp
using InkOnPaper;

using var svg = SvgDocument.Load(File.OpenRead("icon.svg"));
svg.RenderToPng("icon.png", 256, 256); // Render at 256x256 resolution, change the numbers to your liking.
```
