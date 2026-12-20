---
outline: false
---


# Section

A **Section** is a named part of the document, which can span multiple pages.
A **SectionLink** creates a clickable area that takes the reader to its beginning.

It is also possible to [display page numbers](/api-reference/text/page-numbers.md#section-related) for each section, which is particularly useful when generating tables of contents or cross-references.


## Example

Use the same name in both methods: `Section` marks the target, and `SectionLink` leads to it.

In the example below, the first page lists all terms. Clicking one of them opens its definition.

<<< @/snippets/section/example.cs{28,38}

<object data="/api-reference/section.pdf#toolbar=0&navpanes=0" type="application/pdf" class="pdf-viewer">

![The first page, titled 'Glossary', with three blue, underlined links: Array, Bit and Byte.](/api-reference/section-0.webp){.example}

<a href="/api-reference/section.pdf">Open the PDF file</a>

</object>

::: warning
When the given name does not exist, for example because of a typo, the link leads nowhere instead of throwing an exception. If two sections share the same one, the reader may land in the wrong place.
:::


## Inside text

The `Text` element has its own `SectionLink` method, which makes selected words clickable. The first argument is the visible content, the second the name of the target:

```csharp
text.Span("This value is stored in a single ");
text.SectionLink("byte", "Byte").Underline();
```
