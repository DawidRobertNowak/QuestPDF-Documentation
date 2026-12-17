---
outline: false
---


# Width and height

Use these elements to control the horizontal and vertical size of their content.

| Method        | Description                             |
|---------------|-----------------------------------------|
| **Width**     | Sets the exact width of its content.    |
| **MinWidth**  | Sets the minimum width of its content.  |
| **MaxWidth**  | Sets the maximum width of its content.  |
|               |                                         |
| **Height**    | Sets the exact height of its content.   |
| **MinHeight** | Sets the minimum height of its content. |
| **MaxHeight** | Sets the maximum height of its content. |


## Width

The following example shows how text content adjusts to the specified width constraints.
The outer container, marked with a border, is 400 points wide.

- The first two items have a minimum width of 200 points: the short text gets a box 200 points wide, while the long text is wider.
- The last two items have a maximum width of 200 points: the short text keeps its own width, while the long text wraps at 200 points.

Column items stretch to the full width of the column, so the first three items use `AlignLeft` to keep their own width.

<<< @/snippets/constrained/width-example.cs{2,11,17,23,28}

![Inside a frame 400 points wide, four grey boxes: short text in a box 200 points wide; long text in a wider box; short text in a box as wide as the text; long text wrapped in a box 200 points wide.](/api-reference/width.webp){.example}


## Height

The following example shows how content adjusts to the specified height constraints.
The outer container, marked with a border, is 250 points high.

- The first two items have a minimum height of 100 points: the short text gets a box 100 points high, while the long text is taller.
- The last two items have a maximum height of 100 points: the short text keeps its own height, while the item stretched by the row is limited to 100 points.

Row items stretch to the full height of the row, so the first three items use `AlignTop` to keep their own height.

<<< @/snippets/constrained/height-example.cs{2,11,17,23,29}

![Inside a frame 250 points high, four grey boxes side by side: short text in a box 100 points high; long text in a taller box; short text in a box as high as the text; a box stretched by the row and limited to 100 points.](/api-reference/height.webp){.example}


<br>

<!--@include: tip-layout-constraints.md-->
