# Line

Draws a vertical or horizontal line of the given thickness. Its length comes from the layout: all the available height or width.


## Vertical

<<< @/snippets/line/vertical-line-example.cs{6}

![Two texts next to each other with a black vertical line between them.](/api-reference/line-vertical.webp){.example}


## Horizontal

<<< @/snippets/line/horizontal-line-example.cs{6}

![Two texts, one above the other, with a black horizontal line between them.](/api-reference/line-horizontal.webp){.example}

::: warning
A line without length is not visible, and no error is reported. Set the missing size in these cases:

| Line           | Not visible                               | Add      |
|----------------|-------------------------------------------|----------|
| **Vertical**   | Directly in a column item                 | `Height` |
| **Horizontal** | In `AutoItem`, after `AlignCenter` or `Shrink` | `Width`  |
:::

::: tip
To draw a slanted line, add `Rotate`:

```csharp
container.Width(100).Rotate(30).LineHorizontal(2);
```

It does not reserve extra space, so the line can overlap other content. See [Rotate](/api-reference/rotate.md) for details.
:::


## Thickness

<<< @/snippets/line/thickness.cs{6}

![Four black horizontal lines, each twice as thick as the previous one.](/api-reference/line-thickness.webp){.example}

<!--@include: tip-unit.md-->

::: tip
Lines much thinner than 1 point may look uneven on the screen, depending on the zoom level. For a delicate line, choose a lighter color instead.

Thickness 0 does not hide the line: PDF viewers still draw it, as thin as they can.
:::


## Solid color

The default color is black. Use `LineColor` to change it:

<<< @/snippets/line/solid-color.cs{4}

![A blue horizontal line.](/api-reference/line-color-solid.webp){.example}

<!--@include: tip-color.md-->


## Gradient

`LineGradient` blends two or more colors, spread evenly from left to right or from top to bottom. It takes precedence over `LineColor`.

<<< @/snippets/line/gradient.cs{4}

![A horizontal line that changes from light blue to navy.](/api-reference/line-color-gradient.webp){.example}


## Dash pattern

`LineDashPattern` accepts the lengths of dashes and gaps in turn. For example, `[2, 3]` creates a dash of 2 points followed by a 3-point gap. The pattern repeats along the whole line.

<<< @/snippets/line/dash-pattern.cs{5-7}

![Three dashed lines: with short dashes, with long dashes, and with short and long dashes in turn.](/api-reference/line-dash-pattern.webp){.example}

::: warning
The number of values must be even. Otherwise, an exception is thrown.
:::


<div id="complex-example"></div>

## Combining styles

A dash pattern works with both a solid color and a gradient:

<<< @/snippets/line/complex.cs{4-5}

![A dashed line with dashes of three lengths that change from light blue to navy.](/api-reference/line-example.webp){.example}
