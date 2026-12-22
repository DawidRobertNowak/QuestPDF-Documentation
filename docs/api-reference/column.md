---
outline: false
---


# Column

The Column element arranges content vertically, stacking items one below another. 

It supports paging: when needed, child items are split between pages, so the content is not cut off.


## Basic usage

To build a Column, add items with the `Item` method.
In the example below, three of them, each with a different height, are stacked from top to bottom.

<<< @/snippets/column/simple-example.cs{2-7}

![Three grey boxes stacked vertically, 50, 75 and 100 points tall, each spanning the full width of the column.](/api-reference/column-simple.webp){.example}


## Spacing

You can adjust the vertical spacing between items using the `Spacing` method.

<<< @/snippets/column/spacing-example.cs{4}

![The same three boxes, 50, 75 and 100 points tall, separated by equal 25-point gaps.](/api-reference/column-spacing.webp){.example}

<br>

The spacing is given in points. To use [other units](/concepts/length-unit-types.md), convert the value:

```csharp
column.Spacing(5.Mm());
```

::: info Obsolete API in 2026.12
| Obsolete                             | Use instead               |
|--------------------------------------|---------------------------|
| `column.Spacing(5, Unit.Millimetre)` | `column.Spacing(5.Mm())`  |
:::


## Custom spacing

To adjust a single gap, add an empty item with a specific height.

<<< @/snippets/column/custom-spacing-example.cs{5,7,9}

![Four grey boxes, each 50 points tall, stacked vertically with gaps that grow from top to bottom: 10, 20 and 30 points.](/api-reference/column-spacing-custom.webp){.example}


## Uniform item width

By default, every item takes the full width of the Column.
This ensures consistent alignment, but sometimes it can result in unwanted stretching.

To disable this behavior, use the `ShrinkHorizontal` API:

<<< @/snippets/column/disable-uniform-items-width-example.cs{19}

#### Default behavior (consistent item width)

![Three grey boxes with texts of different lengths, stacked vertically; all three boxes have the same full width.](/api-reference/column-item-width-default.webp){.example}

#### Effect with ShrinkHorizontal applied

![Three grey boxes with texts of different lengths, stacked vertically; each box is only as wide as its own text.](/api-reference/column-item-width-shrink-horizontal.webp){.example}
