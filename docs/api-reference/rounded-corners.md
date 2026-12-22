---
outline: false
---

# Rounded corners

Rounds the corners of the background, border and shadow. The content is clipped to the same shape, so add `Padding` to keep text away from the edges.

<div id="consistent-corner-radius"></div>

<<< @/snippets/rounded-corners/consistent.cs{4}

![The text 'Container with rounded corners' in a light blue box with a blue border and all corners equally rounded.](/api-reference/rounded-corners-consistent.webp){.example}

Keep `CornerRadius`, `Background`, `Border` and `Shadow` side by side in the chain, in any order. Separated by another method, they no longer work together.

A radius too large for the box gives fully rounded ends.

<!--@include: tip-unit.md-->


<div id="various-corner-radius"></div>

## Selected corners

| Method                      | Corners      |
|-----------------------------|--------------|
| **CornerRadius**            | All          |
| **CornerRadiusTopLeft**     | Top left     |
| **CornerRadiusTopRight**    | Top right    |
| **CornerRadiusBottomLeft**  | Bottom left  |
| **CornerRadiusBottomRight** | Bottom right |

These methods can be chained. If two of them set the same corner, the last one is used.

<<< @/snippets/rounded-corners/various.cs{3-4}

![The text 'Speech bubble with one square corner' in a light blue box; only its bottom-left corner is not rounded.](/api-reference/rounded-corners-various.webp){.example}


## Border on one side

A [border](/api-reference/border.md) set only on selected sides follows the rounded shape too:

<<< @/snippets/rounded-corners/left-border.cs{2-3}

![The text 'The invoice has been paid in full.' in a light green box with rounded corners and a thick dark green line on the left.](/api-reference/rounded-corners-left-border.webp){.example}


<div id="image-example"></div>

## Image

Clipping works for images as well. To get a circle, use a square image and a radius equal to half its side.

<<< @/snippets/rounded-corners/image.cs{2}

![A mountain landscape photo with rounded corners.](/api-reference/rounded-corners-image.webp){.example}


<div id="complex-example"></div>

## Table

The outer cells are clipped together with the table, so they need no corner settings of their own.

<<< @/snippets/rounded-corners/complex.cs{3}

![A table of products and prices with a grey header; its four outer corners are rounded.](/api-reference/rounded-corners-complex.webp){.example}
