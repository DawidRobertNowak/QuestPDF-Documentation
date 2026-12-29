---
outline: false
---

# Execution order

QuestPDF uses a fluent API with method chaining to define your document's structure and appearance.
The order of calls is important: each one applies to everything that follows, so rearranging them may lead to different visual outcomes.


## Padding and background

In the example below, `Background` colors the padding only when it comes first:

<<< @/snippets/code-pattern-execution-order/example.cs{7-8,13-14}

![Two bordered boxes. The first is completely blue, in the second only the text has a blue background, with a white margin around it.](/patterns-and-practices/code-pattern-execution-order.webp){.example}


## Centered text

Methods called after `Text` change only the text itself. In the example below, the first `AlignCenter` also moves the border, while the second one leaves it in place:

<<< @/snippets/code-pattern-execution-order/centered-text.cs{8,17}

![Two blue boxes. In the first one, a small bordered text stands in the center and its lines start at the same point. In the second, the border takes the full width and each line is centered.](/patterns-and-practices/code-pattern-execution-order-centered-text.webp){.example}


## Any order

These methods can be freely swapped:

- `Background`, `Border`, `CornerRadius` and `Shadow`, when they stand next to each other,
- `Width` and `Height`,
- text styles placed after `Text`, such as `Bold` and `FontSize`.
