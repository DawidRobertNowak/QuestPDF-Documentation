---
outline: false
---


# Paragraph Style

Controls how blocks of text are arranged: their alignment, spacing, indentation and line limit.

Unlike [text style](/api-reference/text/text-style.md), which can be different for each span, these settings always cover the entire `Text` element.


## Text Alignment

Determines how text is positioned horizontally within its container.

The method can be called directly on the text:

```csharp
container
    .Text("Sample text")
    .AlignCenter();
```

When the content consists of spans, call it anywhere inside the handler. It affects all of them:

<<< @/snippets/paragraph-style/alignment-with-spans.cs

![Two centered lines of text: 'Centering applies to both spans,' in regular weight and the shorter 'bold only to this one.' in bold.](/api-reference/text-paragraph-alignment-spans.webp){.example}

Available alignment options:

| Method          | Position of the lines                                                                                 |
|-----------------|-------------------------------------------------------------------------------------------------------|
| **AlignLeft**   | On the left side.                                                                                     |
| **AlignCenter** | In the center, with equal space on both sides.                                                        |
| **AlignRight**  | On the right side.                                                                                    |
| **AlignStart**  | On the left for left-to-right languages, on the right for right-to-left ones. This is the default.    |
| **AlignEnd**    | On the right for left-to-right languages, on the left for right-to-left ones.                         |
| **Justify**     | Along both sides. The spaces between words are widened, except in the last line of each paragraph.    |

The library does not detect the language on its own. For right-to-left text, set the [content direction](/api-reference/content-direction.md).

<<< @/snippets/paragraph-style/text-alignment.cs{10,17,23,30}

![Four grey boxes with text: aligned to the left, centered, aligned to the right, and justified, where every line except the last reaches both edges.](/api-reference/text-paragraph-alignment.webp){.example}

An [alignment](/api-reference/alignment.md) applied to the container, for example `.AlignCenter().Text("...")`, has the same effect only when `Text` directly follows it. Otherwise, the text moves as one block, and its lines stay aligned to the start.


## Default Text Style

Applies a consistent style for the whole content within the Text element. Individual spans can override it.

This method is available only inside the handler.

<<< @/snippets/paragraph-style/default-text-style.cs{3-6}

![A sentence in a thin, tightly spaced font with one word, 'significant', in a very bold, widely spaced font on a grey background.](/api-reference/text-paragraph-default-style.webp){.example}


## Paragraph Spacing

Adjusts the vertical gap between successive paragraphs for improved readability.
A new paragraph starts after each line break, created with the `Line` method or the `\n` character.

<<< @/snippets/paragraph-style/spacing.cs{3}

![Three paragraphs with a small vertical gap between them.](/api-reference/text-paragraph-spacing.webp){.example}

<!--@include: ../tip-unit.md-->


## First Line Indentation

Specifies the horizontal offset of the first line in a paragraph.
Commonly used to visually separate paragraphs in a block of text.

<<< @/snippets/paragraph-style/first-line-indentation.cs{3}

![Three paragraphs without gaps between them; the first line of each one is moved to the right.](/api-reference/text-paragraph-first-line-indentation.webp){.example}


## Clamp Line With Ellipsis

Limits the number of visible lines, truncating overflow text with an ellipsis to maintain layout consistency. It applies to the entire `Text` element, not to each paragraph separately.

In the example below, the same text is shown twice: in full and shortened.

<<< @/snippets/paragraph-style/clamp-lines.cs{14}

![Two grey boxes: the first contains the full text, the second only its first three lines, ending with an ellipsis.](/api-reference/text-paragraph-clamp-lines.webp){.example}

It is also possible to customize the ellipsis:

<<< @/snippets/paragraph-style/clamp-lines-with-custom-ellipsis.cs{3}

![Three lines of text, the last one ending with three dots in square brackets.](/api-reference/text-paragraph-clamp-lines-custom-ellipsis.webp){.example}

::: warning
Each gap added by `ParagraphSpacing` uses up one line of the limit, so less text is visible than expected.
:::
