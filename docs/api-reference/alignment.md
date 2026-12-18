---
outline: false
---


# Alignment

Positions its content within the available space.
Horizontal and vertical methods can be used independently or combined.

### Horizontal

| Method          | Content position                                      |
|-----------------|-------------------------------------------------------|
| **AlignLeft**   | On the left                                           |
| **AlignCenter** | In the center, with equal space on the left and right |
| **AlignRight**  | On the right                                          |

### Vertical

| Method          | Content position                                |
|-----------------|-------------------------------------------------|
| **AlignTop**    | At the top                                      |
| **AlignMiddle** | In the middle, with equal space above and below |
| **AlignBottom** | At the bottom                                   |


## Example

Without alignment, the content is given all the available space.
Alignment gives it only the space it needs: `AlignCenter` limits the width and `AlignMiddle` the height.
In the example below, the grey background marks the space given to the text.

<<< @/snippets/alignment/example.cs{2,3}

<div class="example-pair">
<div>

#### Without alignment

![A large grey box that fills all the available space, with the text 'Sample text' in the top left corner.](/api-reference/alignment-without.webp){.example}

</div>
<div>

#### With alignment

![A small grey box in the center of the available space, only as large as the text 'Sample text' and its padding.](/api-reference/alignment.webp){.example}

</div>
</div>
