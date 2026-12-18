---
outline: false
---


# Page break

Forces the content that follows to start on a new page.
Use it to separate parts of a document, such as chapters, sections or appendices.


## Example

To start a new page, add `PageBreak` as a separate item of a [Column](/api-reference/column).
In the example below, the second chapter begins at the top of the next page instead of directly under the first one.

<<< @/snippets/page-break/example.cs{9-12}

#### Without PageBreak

<div class="sheets">

![The first page: Chapter 1, and Chapter 2 starting right below it.](/api-reference/page-break-without-0.webp){.example}
![The second page: the rest of Chapter 2.](/api-reference/page-break-without-1.webp){.example}

</div>

#### With PageBreak

<div class="sheets">

![The first page: Chapter 1, the blue text 'Page break used here' below it, and empty space down to the bottom.](/api-reference/page-break-0.webp){.example}
![The second page, starting with Chapter 2.](/api-reference/page-break-1.webp){.example}

</div>

::: warning
A page break at the very beginning or end of a document leaves an empty page.
This often happens when every item in a loop ends with `PageBreak`.
:::
