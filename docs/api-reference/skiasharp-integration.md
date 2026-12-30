---
outline: false
---

# SkiaSharp integration

[SkiaSharp](https://github.com/mono/SkiaSharp) is a free drawing library with an MIT license. Use it for graphics that are easier to create with code than with [SVG text](/api-reference/complex-graphics.md), or for effects such as blur.

Install it separately:

```bash
dotnet add package SkiaSharp
```

On a Linux server, add one more package:

```bash
dotnet add package SkiaSharp.NativeAssets.Linux.NoDependencies
```


## Helper methods

<div id="helper-script"></div>

Add this class to your project:

<<< @/snippets/skia-sharp-integration/helpers.cs{8,24}

| Method                        | Result                    | When to use            |
|-------------------------------|---------------------------|------------------------|
| **SkiaSharpSvgCanvas**        | Vector, sharp at any size | Shapes, lines and text |
| **SkiaSharpRasterizedCanvas** | Image made of pixels      | Blur and other effects |

Both take all the available space, so set the width and height.


## SVG

In the example below, a loop draws the hour marks of a clock:

<<< @/snippets/skia-sharp-integration/svg.cs{4 cs fold}

![A light blue clock without numbers that shows ten past ten.](/api-reference/skiasharp-integration-svg.webp){.example}

::: warning
SVG does not support all SkiaSharp effects. For example, a shape with a blur or shadow filter disappears without an error. Draw it with `SkiaSharpRasterizedCanvas` instead.
:::


## Rasterization

In the example below, a blurred photo is the background of a title:

<<< @/snippets/skia-sharp-integration/rasterized.cs{4}

![The white title 'Travel report' on a blurred photo of a sunset.](/api-reference/skiasharp-integration-rasterized.webp){.example}

[Rounded corners](/api-reference/rounded-corners.md) and [shadows](/api-reference/shadow.md) are built into QuestPDF, so they do not need SkiaSharp.
