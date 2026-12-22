---
outline: false
---

# Border

Draws a line around the content, on all sides or only on selected ones.

The line takes no extra space and can cover the content, so add `Padding` after it.

<<< @/snippets/border/simple-example.cs{2}

![A light blue box with a darker blue frame and a tip about using borders.](/api-reference/border-simple.webp){.example}


<div id="thickness"></div>
<div id="consistent-thickness"></div>
<div id="various-thickness"></div>

## Sides and thickness

| Method               | Sides          |
|----------------------|----------------|
| **Border**           | All            |
| **BorderVertical**   | Left and right |
| **BorderHorizontal** | Top and bottom |
| **BorderTop**        | Top            |
| **BorderBottom**     | Bottom         |
| **BorderLeft**       | Left           |
| **BorderRight**      | Right          |

These methods can be chained. If two of them set the same side, the last one is used. The default color is black.

<<< @/snippets/border/thickness.cs{2-4}

![The text 'Sample text' in a black frame: thin on the left and right, thicker at the top and thickest at the bottom.](/api-reference/border-thickness-various.webp){.example}

<!--@include: tip-unit.md-->


## Solid color

`Border` accepts a color as the second argument. For selected sides, set it with `BorderColor`:

<<< @/snippets/border/solid-color.cs{3}

![The text 'Heading with a bottom border' with a blue line under it, as wide as the available space.](/api-reference/border-color-solid.webp){.example}

<!--@include: tip-color.md-->


## Gradient

`BorderLinearGradient` blends two or more colors, spread evenly. The thickness still has to be set separately.

The first argument is the angle in degrees, measured clockwise: 0 runs from left to right, 90 from top to bottom. The second is an array of colors.

<<< @/snippets/border/gradient.cs{10}

![Three square frames that change from light blue to navy: from left to right, diagonally, and from top to bottom.](/api-reference/border-color-gradient.webp){.example}


## Alignment

The line can be drawn on either side of the box edge or centered on it.

| Method                     | Position of the line                         |
|----------------------------|----------------------------------------------|
| **BorderAlignmentMiddle**  | Centered on the edge (default)               |
| **BorderAlignmentInside**  | Inside the box (default for rounded corners) |
| **BorderAlignmentOutside** | Outside the box                              |

In the example below, all grey boxes have the same size, and the half-transparent line reveals their edges.

<<< @/snippets/border/alignment.cs{9,16,23}

![Three grey boxes with thick blue frames: the first frame lies within the box, the second is half inside and half outside, and the third surrounds it.](/api-reference/border-alignment.webp){.example}


## Rounded corners

Call `CornerRadius` directly before or after `Border`. See [all options and examples](/api-reference/rounded-corners.md).


<div id="examples"></div>
<div id="advanced-style"></div>

## Multiple borders

Methods called one after another describe a single border, so only the last color is used. To draw a second one, put `Container` between them:

<<< @/snippets/border/multiple.cs{4}

![The text 'Thin frame with a thick left border' in a grey frame with a blue line on the left.](/api-reference/border-multiple.webp){.example}
