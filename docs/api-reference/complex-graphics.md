---
outline: false
---

# Complex graphics

Shapes without a built-in method, such as arrows or slanted edges, can be drawn as [SVG](/api-reference/image/svg.md). Write a function that receives the available size and returns the image, so it always fits the content.

<div id="rounded-rectangle"></div>
<div id="dotted-line"></div>

::: tip
Some effects do not need SVG: [gradients](/api-reference/background.md#gradient), [rounded corners](/api-reference/rounded-corners.md), [shadows](/api-reference/shadow.md) and [dotted lines](/api-reference/line.md#dash-pattern).
:::


## Slanted header

The shape is drawn in `BackgroundLayer`, so it is as large as the text with its padding.

<<< @/snippets/complex-graphics/slanted-header.cs{2,4}

![The white title 'Annual report' on a blue background with a slanted bottom edge.](/api-reference/complex-graphics-slanted-header.webp){.example}

::: warning
Always use `FormattableString.Invariant`. Some system languages write decimal numbers with a comma, which makes the shape disappear without an error.
:::


## Order status

One function can draw the same shape in different colors and sizes:

<<< @/snippets/complex-graphics/order-status.cs{10-11,19}

![Three arrows in a row: 'Ordered' and 'Shipped' in blue, 'Delivered' in grey.](/api-reference/complex-graphics-order-status.webp){.example}

To draw with code instead of SVG text, see [SkiaSharp integration](/api-reference/skiasharp-integration.md).
