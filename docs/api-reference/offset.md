---
outline: false
---


# Offset

Moves content horizontally and vertically from its original position.
The size and the surrounding layout do not change, so the moved content can overlap other elements.

| Method      | Negative value | Positive value |
|-------------|----------------|----------------|
| **OffsetX** | To the left    | To the right   |
| **OffsetY** | Up             | Down           |


## Example

In the example below, the blue border marks the original position, and the grey background moves together with the text.

<<< @/snippets/offset/example.cs{4,5}

![An empty blue frame and a grey box of the same size with the text 'Moved content'; the box is moved to the right and slightly down from the frame.](/api-reference/offset.webp){.example}


::: info Obsolete API in 2026.6
| Obsolete                   | Use instead             |
|----------------------------|-------------------------|
| `container.TranslateX(30)` | `container.OffsetX(30)` |
| `container.TranslateY(15)` | `container.OffsetY(15)` |
:::
