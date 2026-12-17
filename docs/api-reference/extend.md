# Extend and shrink

These elements control how much of the available space their content takes: `Extend` makes it fill the available space, `Shrink` makes it take only the space it needs.
This matters where a parent decides the size of its items: a column stretches its items to its full width but gives each item only the height of its content, while a row stretches its items to its full height.

| Method               | Description                                                                              |
|----------------------|------------------------------------------------------------------------------------------|
| **Extend**           | Forces its content to occupy entire available space, maximizing both width and height.   |
| **ExtendVertical**   | Forces its content to occupy entire available vertical space, maximizing height usage.   |
| **ExtendHorizontal** | Expands its content to occupy entire available horizontal space, maximizing width usage. |
|                      |                                                                                          |
| **Shrink**           | Shrinks both vertically and horizontally.                                                |
| **ShrinkVertical**   | Minimizes content height to the minimum, optimizing vertical space.                      |
| **ShrinkHorizontal** | Minimizes content width to the minimum, optimizing horizontal space.                     |


## Extend

In a column, each item takes only the height of its content.
`ExtendVertical` makes an item fill the remaining height instead, whatever its content is.
In the example below, the notes box reaches the bottom of the page.

<<< @/snippets/extend/example.cs{12}

<div class="example-pair">
<div>

#### Without ExtendVertical

![A page with the heading 'Inspection report' and below it a bordered box as high as its text 'Notes:'; the rest of the page is empty.](/api-reference/extend-without.webp){.example}

</div>
<div>

#### With ExtendVertical

![The same page where the bordered box with 'Notes:' reaches down to the bottom margin of the page.](/api-reference/extend.webp){.example}

</div>
</div>


## Shrink

In a row, each item takes the full height of the row.
`ShrinkVertical` gives an item only the height its content needs, whatever that content is.
In the example below, the status label stays as high as its text.

<<< @/snippets/shrink/example.cs{10}

<div class="example-pair">
<div>

#### Without ShrinkVertical

![An order description in three lines and, next to it, a green 'Shipped' label stretched to the height of all three lines.](/api-reference/shrink-without.webp){.example}

</div>
<div>

#### With ShrinkVertical

![The same order description where the green 'Shipped' label is only as high as its text.](/api-reference/shrink.webp){.example}

</div>
</div>
