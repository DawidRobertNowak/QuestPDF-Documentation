---
outline: false
---


# Section

A **Section** is a named part of the document, which can span multiple pages.
A **SectionLink** creates a clickable area that takes the reader to its beginning.

It is also possible to [display page numbers](/api-reference/text/page-numbers.md#section-related) for each section, which is particularly useful when generating tables of contents or cross-referencing sections.


## Example

Use the same name in both methods: `Section` marks the target, and `SectionLink` leads to it.

In the example below, the first page lists all terms. Clicking one of them opens its definition.

<<< @/snippets/section/example.cs{28,38}

<object data="/api-reference/section.pdf#toolbar=0&navpanes=0" type="application/pdf" class="pdf-viewer">

![The first page, titled 'Glossary', with three blue, underlined links: Array, Bit and Byte.](/api-reference/section-0.webp){.example}

<a href="/api-reference/section.pdf">Open the PDF file</a>

</object>

::: warning
When no section has the given name, for example because of a typo, the link leads nowhere and no exception is thrown. When two sections share a name, it may open the wrong one.
:::


## Inside text

The `Text` element has its own `SectionLink` method, which turns selected words into a link. The first argument is the displayed text, and the second is the section name:

```csharp
text.Span("This value is stored in a single ");
text.SectionLink("byte", "Byte").Underline();
```
