---
outline: false
---

# Injecting custom content

The `Element` method places an image, an icon or any other layout element between words.

::: danger
The element must fit within one line and cannot span multiple pages. Otherwise, an exception is thrown.
:::


## Image

Always set the `Height` or `Width` of the image. Without either of them, it is too large for the line.

In the example below, a negative bottom padding lowers the icons, so they line up with the letters.

<<< @/snippets/text-inject-content/inject-image.cs{5-8,13-16 csharp}

![A sentence with a green check mark icon before the word 'pass' and a red cross icon before 'fail'.](/api-reference/text-inject-image.webp){.example}


## SVG

Vector icons work the same way and stay sharp at any zoom level:

<<< @/snippets/text-inject-content/inject-svg.cs{5-8 csharp}

![A two-line sentence with a mail synchronization icon before its last word.](/api-reference/text-inject-svg.webp){.example}


## Position

The injected element can be positioned in relation to the text baseline or font edges.

| `TextInjectedElementAlignment` | Position of the element                             |
|--------------------------------|-----------------------------------------------------|
| **AboveBaseline** | Bottom edge on the baseline (default)               |
| **BelowBaseline** | Top edge on the baseline                            |
| **Top**           | Top edge aligned with the top of the font           |
| **Bottom**        | Bottom edge aligned with the bottom of the font     |
| **Middle**        | Center halfway between the top and bottom of the font |

The example below shows all of them:

<<< @/snippets/text-inject-content/inject-position.cs{13 csharp}

![Five lines of text, each with a blue square at a different height: on the baseline, below it, at the top, at the bottom and in the middle.](/api-reference/text-inject-position.webp){.example}

::: warning
`Top`, `Bottom` and `Middle` ignore the font size and always assume 14 points. In much smaller or larger text, the element is not aligned correctly.
:::
