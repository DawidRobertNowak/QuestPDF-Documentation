---
outline: false
---


# Keep together

Keeps its content on a single page.
If there is not enough space left, all of it moves to the next one instead of being split.
Use it for elements that belong to each other, such as a heading with its paragraph, an image with a caption or a signature block.

[ShowEntire](#show-entire) is a similar method with one important difference: content taller than the page causes an error.


## Example

Call `KeepTogether` before any element, from a single text to a whole table.
It will not be split unless it is taller than the page.

In the example below, it is applied to each chapter. The first two fit, so they stay in place, and the third moves to the next page as a whole.
Without `KeepTogether`, the last heading is left alone at the bottom, separated from the text.

<<< @/snippets/keep-together/example.cs{9}

#### Without KeepTogether

<div class="sheets">

![The first page: Chapter 1, Chapter 2 and only the heading of Chapter 3 at the bottom.](/api-reference/keep-together-without-0.webp){.example}
![The second page: the text of Chapter 3 without its heading.](/api-reference/keep-together-without-1.webp){.example}

</div>

#### With KeepTogether

<div class="sheets">

![The first page: Chapter 1 and Chapter 2, with empty space at the bottom.](/api-reference/keep-together-0.webp){.example}
![The second page: the whole Chapter 3, the heading and its text.](/api-reference/keep-together-1.webp){.example}

</div>

::: warning
Content taller than the page is split despite `KeepTogether`.
If it starts at the very top, an empty page also appears before it.
:::


## Show entire

Choose `ShowEntire` when a split would make the document useless, for example in a shipping label or a certificate.
It is called the same way:

```csharp
container
    .ShowEntire()
    .Text(Placeholders.LoremIpsum());
```

::: danger
Content taller than the page causes a `DocumentLayoutException`, and the document is not generated.
:::

::: info Obsolete API in 2026.12
| Obsolete                         | Use instead                  |
|----------------------------------|------------------------------|
| `container.PreventPageBreak()`   | `container.KeepTogether()`   |
:::
