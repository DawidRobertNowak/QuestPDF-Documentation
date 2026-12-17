---
outline: false
---


# Z-Index

By default, the library draws content in the order it is defined, which may not always be the desired behavior.
This element allows you to alter the rendering order, ensuring that the content is displayed in the correct sequence.

The default z-index is 0, unless a different value is inherited from a parent container.
Higher values are rendered above lower values.

## Example

The following example shows how to use the `ZIndex` element to create visually appealing pricing tables.
The example uses a local helper function, `PricingItem`, that draws the content of one column.

<<< @/snippets/zindex/example.cs{11 cs fold}

The middle column extends beyond its space with negative padding, so it overlaps its neighbors.
The columns are drawn in the order they are defined, so by default the middle column covers the left one and is covered by the right one.

#### Without ZIndex

![A pricing table whose middle column overlaps the left column but is covered by the right column.](/api-reference/zindex-zero.webp){.example}

#### ZIndex(1)

![A pricing table whose middle column is drawn above both neighboring columns.](/api-reference/zindex-positive.webp){.example}

#### ZIndex(-1)

![A pricing table whose middle column is drawn below both neighboring columns.](/api-reference/zindex-negative.webp){.example}


::: info Obsolete API in 2026.12
| Obsolete                                       | Use instead                                    |
|------------------------------------------------|------------------------------------------------|
| `row.RelativeItem()`                           | `row.FlexItem()`                               |
| `container.Element(c => c.Text("Content"))`    | `container.Compose(c => c.Text("Content"))`    |
:::
