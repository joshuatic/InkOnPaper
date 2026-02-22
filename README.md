# InkOnPaper

A lightweight SVG renderer for .NET Apps built on SkiaSharp.

## Installation

```bash
dotnet add package InkOnPaper
```

## Usage

```csharp
using InkOnPaper;

using var svg = SvgDocument.Load(File.OpenRead("icon.svg"));
svg.RenderToPng("icon.png", 256, 256);
```

## Features
- SVG parsing (rect, path)
- SkiaSharp rendering
- Cross-platform

## Status
Currently in development. Expect features to break or change.

## Licensing
This project is licensed under the MIT License, visit the [LICENSE](LICENSE) file for more information.