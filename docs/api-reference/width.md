---
outline: false
---


# Width and height

Use these elements to control the horizontal and vertical size of their content.

| Method        | Size of the content |
|---------------|---------------------|
| **Width**     | Exact width         |
| **MinWidth**  | Minimum width       |
| **MaxWidth**  | Maximum width       |
|               |                     |
| **Height**    | Exact height        |
| **MinHeight** | Minimum height      |
| **MaxHeight** | Maximum height      |


## Width

The following example shows how text content adjusts to the specified width constraints.
The outer container, marked with a border, is 400 points wide.

- The first two items have a minimum width of 200 points: the short text gets a box of exactly that size, while the long one is wider.
- The last two have a maximum width of 200 points: the short text keeps its own size, while the long one wraps.

A column stretches its items to the full width, so the first three use `AlignLeft` to prevent that.

<<< @/snippets/constrained/width-example.cs{2,11,17,23,28}

![Inside a frame 400 points wide, four grey boxes: short text in a box 200 points wide; long text in a wider box; short text in a box as wide as the text; long text wrapped in a box 200 points wide.](/api-reference/width.webp){.example}


## Height

The following example shows how content adjusts to the specified height constraints.
The outer container, marked with a border, is 250 points high.

- The first two items have a minimum height of 100 points: the short text gets a box of exactly that size, while the long one is taller.
- The last two have a maximum height of 100 points: the short text keeps its own size, while the box stretched by the row stops at the limit.

A row stretches its items to the full height, so the first three use `AlignTop` to prevent that.

<<< @/snippets/constrained/height-example.cs{2,11,17,23,29}

![Inside a frame 250 points high, four grey boxes side by side: short text in a box 100 points high; long text in a taller box; short text in a box as high as the text; a box stretched by the row and limited to 100 points.](/api-reference/height.webp){.example}


<br>

<!--@include: tip-layout-constraints.md-->
