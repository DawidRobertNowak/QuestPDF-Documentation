---
outline: false
---

# Dynamic Images

Images created in code, such as maps or charts, look best when their resolution matches the size on the page. A dynamic image does this for you: provide a function, and QuestPDF calls it with the required width and height in pixels.

<<< @/snippets/image/dynamic-image.cs{13,16}

![A sentence about the flag of Poland with a sharp drawing of it below: a white stripe above a red one.](/api-reference/image-dynamic.webp){.example}

QuestPDF calculates `size` from the layout. Here, the flag takes 300 × 187.5 points, which gives 1200 × 750 pixels at the default 288 DPI.

The function returns a PNG, JPEG or WEBP file as a byte array, so any drawing library can be used. See [SkiaSharp integration](/api-reference/skiasharp-integration.md) to install the one from this example.

::: warning
A dynamic image fills all available space. Limit its height, for example with `Height` or `AspectRatio`. Otherwise, it takes the rest of the page and moves the following content to the next one.
:::

::: tip
Graphics made of shapes and text are better generated as SVG: `container.Svg(size => ...)`. They stay sharp at any zoom level. See [Charts](/api-reference/charts.md) for examples.
:::


## DPI and size in points

A line drawn with the same number of pixels becomes thinner as the DPI grows. To keep its thickness, calculate the number of pixels from it:

```csharp
container.Image(payload =>
{
    // 1 point in pixels
    var lineThickness = 1 * payload.Dpi / 72f;

    return DrawMap(payload.ImageSize, lineThickness);
});
```

| Property           | Description                 |
|--------------------|-----------------------------|
| **ImageSize**      | Size to draw, in pixels     |
| **AvailableSpace** | Size on the page, in points |
| **Dpi**            | Density of pixels           |

See [Optimization](/api-reference/image/optimization.md#image-dpi) to change the DPI.
