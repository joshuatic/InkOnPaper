# InkOnPaper

A lightweight SVG renderer for .NET built on SkiaSharp.

## Usage

```csharp
using InkOnPaper;

using var fs = File.OpenRead("icon.svg");
var doc = SvgDocument.Load(fs);
doc.SavePng("icon.png");
```

## Features
- SVG parsing (rect, path)
- SkiaSharp rendering
- Cross-platform

## Status
Currently in development. Expect features to break or change.

## Licensing
This project is licensed under the MIT License, visit the [LICENSE](LICENSE) file for more information.