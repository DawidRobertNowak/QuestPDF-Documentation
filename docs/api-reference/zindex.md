---
outline: false
---


# Z-Index

By default, the library draws content in the order it is defined.
This element allows you to change that.

The default z-index is 0, unless a different value is inherited from a parent container.
Higher values are rendered above lower ones.

## Example

The following example shows how to use the `ZIndex` element in a pricing table.
A local helper function, `PricingItem`, draws the content of one column.

<<< @/snippets/zindex/example.cs{11 cs fold}

The middle column extends beyond its space with negative padding, so it overlaps the neighbors.
Without `ZIndex`, it would cover the left one but stay under the right one.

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
