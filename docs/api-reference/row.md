---
outline: false
---


# Row

Draws a collection of elements horizontally.

It supports paging functionality, allowing content to flow naturally across multiple pages when needed.
When required, child items are split across pages, ensuring that the content is not cut off.


## Item Types

For a row element with a width of 100 points that has three items (a flex item of weight 1, a flex item of weight 5, and a fixed item of 10 points),
the items will occupy sizes of 15 points, 75 points, and 10 points respectively.

| Method        | Description                                                                                                                                                                                                                                                                                                        |
|---------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **FixedItem** | Adds a new item to the row element with a specified constant size.                                                                                                                                                                                                                                                 |
| **FlexItem**  | Adds a new item to the row element. This item occupies space proportionally to other flex items.                                                                                                                                                                                                                   |
| **AutoItem**  | Adds a new item to the row element. It requests as much horizontal space as its content requires. **Warning**: It doesn't adjust its size based on other items and may frequently result in layout exceptions. It is recommended to use this API in conjunction with the [MaxWidth](/api-reference/width.md) element. |

FixedItem takes its size in points. To use other units, convert the value with the `Mm`, `Cm` or `Inch` methods:

```csharp
row.FixedItem(5.Cm());
```

<!--@include: tip-unit.md--> 

::: info Obsolete API in 2026.12
| Obsolete                               | Use instead             |
|----------------------------------------|-------------------------|
| `row.RelativeItem(2)`                  | `row.FlexItem(2)`       |
| `row.ConstantItem(100)`                | `row.FixedItem(100)`    |
| `row.ConstantItem(5, Unit.Centimetre)` | `row.FixedItem(5.Cm())` |
| `row.Spacing(5, Unit.Millimetre)`      | `row.Spacing(5.Mm())`   |
:::


## Basic usage

The Row element uses a lambda function to define its content.
Inside the lambda, you can add multiple items using the `FixedItem`, `FlexItem` and `AutoItem` methods.

<<< @/snippets/row/simple-example.cs{3,5,10,15}

![A row of three grey boxes labeled 100pt, 75pt and 150pt; each box is as wide as its label says.](/api-reference/row-simple.webp){.example}


## Spacing

You can adjust the horizontal spacing between items using the `Spacing` method.

<<< @/snippets/row/spacing-example.cs{6}

![Three grey boxes in a row, separated by equal gaps; their widths follow the ratio 2 : 3 : 5.](/api-reference/row-spacing.webp){.example}

<br>

The spacing is given in points. To use other units, convert the value:

```csharp
row.Spacing(5.Mm());
```

<!--@include: tip-unit.md--> 


## Custom spacing

You can adjust the spacing between items individually by adding an empty FixedItem with a specific width.

<<< @/snippets/row/custom-spacing-example.cs{6,8,10}

![Four equally wide grey boxes in a row, separated by gaps that grow from left to right: 10, 20 and 30 points.](/api-reference/row-spacing-custom.webp){.example}


## Uniform item height

By default, all items in a Row match the height of the tallest item. 
This ensures consistent visual alignment, but sometimes it can result in unwanted visual stretching.

To disable this behavior, use the `ShrinkVertical` API:

<<< @/snippets/row/disable-uniform-items-height-example.cs{15}

#### Default behavior (consistent item height)

![Two grey boxes side by side: the left one holds four lines of text, the right one a single line, and both boxes have the same height.](/api-reference/row-item-height-default.webp){.example}

#### Effect with ShrinkVertical applied

![Two grey boxes side by side: the left one holds four lines of text, the right one a single line, and each box is only as tall as its own text.](/api-reference/row-item-height-shrink-vertical.webp){.example}
