---
outline: false
---


# Row

The Row element arranges content horizontally, placing items side by side.

It supports paging: when needed, child items are split between pages, so the content is not cut off.


## Item Types

| Method        | Width in the row                                                                                                                                                                                                           |
|---------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **FixedItem** | Exactly the specified size.                                                                                                                                                                                                |
| **FlexItem**  | A share of the remaining space, proportional to its weight. The default weight is 1, so items of equal width need no value.                                                                                                |
| **AutoItem**  | As much as the content needs. **Warning**: Other items are not taken into account, which may frequently result in layout exceptions. It is recommended to combine it with the [MaxWidth](/api-reference/width.md) element. |

FixedItem takes its size in points. To use [other units](/concepts/length-unit-types.md), convert the value with the `Mm`, `Cm` or `Inch` methods:

```csharp
row.FixedItem(5.Cm());
```

::: info Obsolete API in 2026.12
| Obsolete                               | Use instead             |
|----------------------------------------|-------------------------|
| `row.RelativeItem(2)`                  | `row.FlexItem(2)`       |
| `row.ConstantItem(100)`                | `row.FixedItem(100)`    |
| `row.ConstantItem(5, Unit.Centimetre)` | `row.FixedItem(5.Cm())` |
| `row.Spacing(5, Unit.Millimetre)`      | `row.Spacing(5.Mm())`   |
:::


## Basic usage

To build a Row, add items with the `FixedItem`, `FlexItem` and `AutoItem` methods.
In the example below, the first one has a fixed width, and the other two share the remaining space: the last gets twice as much.

<<< @/snippets/row/simple-example.cs{3,5,10,15}

![A row of three grey boxes labeled 100pt, 75pt and 150pt; each box is as wide as its label says.](/api-reference/row-simple.webp){.example}


## Spacing

You can adjust the horizontal spacing between items using the `Spacing` method.

<<< @/snippets/row/spacing-example.cs{6}

![Three grey boxes in a row, separated by equal gaps; their widths follow the ratio 2 : 3 : 5.](/api-reference/row-spacing.webp){.example}

<br>

The spacing is given in points. To use [other units](/concepts/length-unit-types.md), convert the value:

```csharp
row.Spacing(5.Mm());
```


## Custom spacing

To adjust a single gap, add an empty FixedItem with a specific width.

<<< @/snippets/row/custom-spacing-example.cs{6,8,10}

![Four equally wide grey boxes in a row, separated by gaps that grow from left to right: 10, 20 and 30 points.](/api-reference/row-spacing-custom.webp){.example}


## Uniform item height

By default, all items in a Row match the height of the tallest one. 
This ensures consistent alignment, but sometimes it can result in unwanted stretching.

To disable this behavior, use the `ShrinkVertical` API:

<<< @/snippets/row/disable-uniform-items-height-example.cs{15}

#### Default behavior (consistent item height)

![Two grey boxes side by side: the left one holds four lines of text, the right one a single line, and both boxes have the same height.](/api-reference/row-item-height-default.webp){.example}

#### Effect with ShrinkVertical applied

![Two grey boxes side by side: the left one holds four lines of text, the right one a single line, and each box is only as tall as its own text.](/api-reference/row-item-height-shrink-vertical.webp){.example}
