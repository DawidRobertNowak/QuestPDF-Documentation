---
outline: false
---

# Page Numbers


## Document related

The following methods allow you to inject page numbers into any text container.

| Method                | What it displays                           |
|-----------------------|--------------------------------------------|
| **CurrentPageNumber** | The current page number.                   |
| **TotalPages**        | The total number of pages in the document. |

<<< @/snippets/text-basic/page-number.cs{5,7}

<div class="sheets">

![The first page of a chapter with '1 / 2' at the bottom.](/api-reference/text-page-number-0.webp){.example}
![The second page with the rest of the chapter and '2 / 2' at the bottom.](/api-reference/text-page-number-1.webp){.example}

</div>


## Section related

Page numbers can also be relative to a specific [section](/api-reference/section.md) of the document.

For example, a chapter takes pages 5 to 8. The last column shows the results when the reader is on page 6.

| Method                       | What it displays                  | Result |
|------------------------------|-----------------------------------|--------|
| **BeginPageNumberOfSection** | Where the section starts.         | 5      |
| **EndPageNumberOfSection**   | Where the section ends.           | 8      |
| **PageNumberWithinSection**  | Which page of the section it is.  | 2      |
| **TotalPagesWithinSection**  | How many pages the section takes. | 4      |

In the example below, the first page is a table of contents. Each chapter is a separate section, so the listed numbers stay correct when the text gets longer.

<<< @/snippets/text-basic/page-number-of-section.cs{15,24}

<div class="sheets">

![A table of contents with three chapters: Introduction on page 2, Research on page 3 and Summary on page 4.](/api-reference/text-page-number-of-section-0.webp){.example}
![The chapter 'Introduction' on the second page of four.](/api-reference/text-page-number-of-section-1.webp){.example}

</div>

::: warning
When the given name does not exist, for example because of a typo, the document shows the number 123 instead of throwing an exception.
:::


## Custom formatting

Page numbers accept the same [style methods](/api-reference/text/text-style.md) as regular text, such as `Bold` or `FontColor`.

They can also be formatted, e.g. with leading zeros or as Roman numerals.

<<< @/snippets/text-basic/page-number-format.cs{4}

![The text 'Page 001'.](/api-reference/text-page-number-format.webp){.example}

::: warning
The formatting function can receive `null` instead of a section-related number. QuestPDF processes the document twice, and during the first pass the position of a section may not be known yet. Return a text of the expected length in that case.
:::
