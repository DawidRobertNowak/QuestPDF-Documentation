---
outline: false
---


# Flip

Flips its content to create a mirror image of the same size.

| Method             | What is swapped                            |
|--------------------|--------------------------------------------|
| **FlipHorizontal** | The left side with the right               |
| **FlipVertical**   | The top with the bottom                    |
| **FlipOver**       | Both: left with right, and top with bottom |


## Example

Flipping also changes the position of the content, so text aligned to the left moves to the right side.

In the example below, the first box shows the original text. The next ones are flipped horizontally, vertically and in both directions.

<<< @/snippets/flip/example.cs{13,19,25}

![Four grey boxes with the text 'Sample text', one below another: the original, mirrored from left to right, mirrored from top to bottom, and mirrored in both directions.](/api-reference/flip.webp){.example}
