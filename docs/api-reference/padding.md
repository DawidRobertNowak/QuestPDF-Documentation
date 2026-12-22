---
outline: false
---


# Padding

Adds empty space around its content.
A negative value does the opposite: it lets the content extend beyond the edges of its parent, similarly to negative margins in HTML.

| Method                | Empty space           |
|-----------------------|-----------------------|
| **Padding**           | On all sides          |
| **PaddingHorizontal** | On the left and right |
| **PaddingVertical**   | At the top and bottom |
| **PaddingTop**        | At the top            |
| **PaddingBottom**     | At the bottom         |
| **PaddingLeft**       | On the left           |
| **PaddingRight**      | On the right          |


## Example

These methods can be chained. If two of them apply to the same side, their values add up.
In the example below, the blue border marks the outer edge, and the grey background shows the space left for the text.

<<< @/snippets/padding/simple-example.cs{4-6}

![A blue frame with a grey box inside it containing the text 'Sample text'; the gap between the frame and the box is small above and below, larger on the left and largest on the right.](/api-reference/padding-simple.webp){.example}

<!--@include: tip-unit.md-->


## Negative padding

A negative value is useful when one element should ignore the padding of its parent.
In the example below, the line under the title spans the full width, from edge to edge.

<<< @/snippets/padding/negative-example.cs{2,10}

<div class="example-pair">
<div>

#### Without negative padding

![The bold title 'Payment terms', a blue line as wide as the padded area, and the text 'Due within 14 days.'](/api-reference/padding-negative-without.webp){.example}

</div>
<div>

#### With negative padding

![The same content, where the blue line spans the full width of the image, from edge to edge.](/api-reference/padding-negative.webp){.example}

</div>
</div>
