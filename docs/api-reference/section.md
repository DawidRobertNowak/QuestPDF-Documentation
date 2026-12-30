---
outline: false
---


# Section

A **Section** is a named part of the document, which can span multiple pages.
A **SectionLink** creates a clickable area that takes the reader to its beginning.


## Example

Use the same name in both methods: `Section` marks the target, and `SectionLink` leads to it.

In the example below, the first page lists all terms. Clicking one of them opens its definition.

<<< @/snippets/section/example.cs{28,38 cs fold}

<object data="/api-reference/section.pdf#toolbar=0&navpanes=0" type="application/pdf" class="pdf-viewer">

![The first page, titled 'Glossary', with three blue, underlined links: Array, Bit and Byte.](/api-reference/section-0.webp){.example}

<a href="/api-reference/section.pdf">Open the PDF file</a>

</object>

::: warning
When the given name does not exist, for example because of a typo, the link leads nowhere instead of throwing an exception. If two sections share the same one, the reader may land in the wrong place.
:::


## Table of contents

Sections also provide [page numbers](/api-reference/text/page-numbers.md#section-related), which stay correct when the content changes. In the example below, each row is a link to a chapter:

<<< @/snippets/section/table-of-contents.cs{9,23,31}

![Three chapter titles connected by dotted lines with their page numbers: Introduction 2, Research 3 and Summary 4.](/api-reference/section-table-of-contents-0.webp){.example}

`MaxWidth` breaks long titles into lines. Without it, a title wider than the page causes an exception.


## Inside text

The `Text` element has its own `SectionLink` method, which makes selected words clickable. The first argument is the visible content, the second the name of the target:

```csharp
text.Span("This value is stored in a single ");
text.SectionLink("byte", "Byte").Underline();
```
