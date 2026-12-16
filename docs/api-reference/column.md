---
outline: false
---


# Column

The Column element arranges content vertically, stacking items one below another. 

It supports paging functionality, allowing content to flow naturally across multiple pages when needed.
When required, child items are split across pages, ensuring that the content is not cut off.


## Basic usage

The Column element uses a lambda function to define its content. 
Inside the lambda, you can add multiple items using the `Item` method.

<<< @/snippets/column/simple-example.cs{2-7}

![Three grey boxes stacked vertically, 50, 75 and 100 points tall, each spanning the full width of the column.](/api-reference/column-simple.webp){.example}


## Spacing

You can adjust the vertical spacing between items using the `Spacing` method.

<<< @/snippets/column/spacing-example.cs{4}

![The same three boxes, 50, 75 and 100 points tall, separated by equal 25-point gaps.](/api-reference/column-spacing.webp){.example}

<br>

The spacing is given in points. To use other units, convert the value:

```csharp
column.Spacing(5.Mm());
```

<!--@include: tip-unit.md--> 

::: info Obsolete API in 2026.12
| Obsolete                             | Use instead               |
|--------------------------------------|---------------------------|
| `column.Spacing(5, Unit.Millimetre)` | `column.Spacing(5.Mm())`  |
:::


## Custom spacing

You can adjust the spacing between items individually by adding an empty item with a specific height.

<<< @/snippets/column/custom-spacing-example.cs{5,7,9}

![Four grey boxes, each 50 points tall, stacked vertically with gaps that grow from top to bottom: 10, 20 and 30 points.](/api-reference/column-spacing-custom.webp){.example}


## Uniform item width

By default, every item in a Column takes the full width available to the column.
This ensures consistent visual alignment, but sometimes it can result in unwanted visual stretching.

To disable this behavior, use the `ShrinkHorizontal` API:

<<< @/snippets/column/disable-uniform-items-width-example.cs{19}

#### Default behavior (consistent item width)

![Three grey boxes with texts of different lengths, stacked vertically; all three boxes have the same full width.](/api-reference/column-item-width-default.webp){.example}

#### Effect with ShrinkHorizontal applied

![Three grey boxes with texts of different lengths, stacked vertically; each box is only as wide as its own text.](/api-reference/column-item-width-shrink-horizontal.webp){.example}
