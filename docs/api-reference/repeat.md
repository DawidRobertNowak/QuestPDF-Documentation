---
outline: false
---


# Repeat

Renders the content on every page that the element next to it takes up, rather than just once.
Use it for a term, a label or an image placed beside a long text.


## Example

Call `Repeat` on an item of a [Row](/api-reference/row) or a cell of a [Table](/api-reference/table/basics).

In the example below, the definition of "Compilation" continues on the second page. With `Repeat`, the term is displayed there too.

<<< @/snippets/repeat/example.cs{33 cs fold}

#### Without Repeat

<div class="sheets">

![The first page: a table of terms and their definitions. The definition of 'Compilation' is cut off by the end of the page.](/api-reference/repeat-without-0.webp){.example}
![The second page: the rest of that definition, with an empty cell on the left, followed by the term 'Function'.](/api-reference/repeat-without-1.webp){.example}

</div>

#### With Repeat

<div class="sheets">

![The first page: a table of terms and their definitions. The definition of 'Compilation' is cut off by the end of the page.](/api-reference/repeat-0.webp){.example}
![The second page: the rest of that definition, with 'Compilation' on the left again, followed by the term 'Function'.](/api-reference/repeat-1.webp){.example}

</div>

::: warning
`Repeat` has no effect on items of a [Column](/api-reference/column) or [Inlined](/api-reference/inlined) element.
:::

::: tip
To show the same header or footer on every page, use [RepeatingHeader and RepeatingFooter](/api-reference/repeating-header-footer).
:::
