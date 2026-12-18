---
outline: false
---


# Stop paging

Renders the content only on the first page where it appears. Any part that does not fit is omitted.
Use it when the beginning is enough, for example in a preview of a long list.


## Example

Call `StopPaging` before any element. To limit it to a smaller area, set a [height](/api-reference/width#height) first.

In the example below, the last three products do not fit on the first page, so they are left out.

<<< @/snippets/stop-paging/example.cs{8}

#### Without StopPaging

<div class="sheets">

![The first page: Chapter 1 and a list with products 1 to 12.](/api-reference/stop-paging-without-0.webp){.example}
![The second page: products 13 to 15, and Chapter 2 below them.](/api-reference/stop-paging-without-1.webp){.example}

</div>

#### With StopPaging

<div class="sheets">

![The first page: Chapter 1 and a list with products 1 to 12.](/api-reference/stop-paging-0.webp){.example}
![The second page: Chapter 2 at the top, without the remaining products.](/api-reference/stop-paging-1.webp){.example}

</div>

::: warning
The omitted part disappears without any error.
If not even the beginning fits in the space left, nothing is displayed at all.
:::

::: tip
To shorten a text to a given number of lines, use [ClampLines](/api-reference/text/paragraph-style#clamp-line-with-ellipsis).
To make the whole content fit, use [ScaleToFit](/api-reference/scale#scale-to-fit).
:::
