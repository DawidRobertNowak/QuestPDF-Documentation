---
outline: false
---


# Repeating header and footer

Draws a header above and a footer below the main content.
If the main content spans multiple pages, the header and the footer are repeated on each of them.

The header and the footer are drawn directly above and below the main content, not at the top and bottom of the page.
To define the header and the footer of the entire page, use the [page slots](/api-reference/page/slots).


## API

| Method              | Description                                                                                                         |
|---------------------|---------------------------------------------------------------------------------------------------------------------|
| **RepeatingHeader** | Draws a header above the main content, repeated on every page the content occupies. The chain continues with the main content. |
| **RepeatingFooter** | Draws a footer below the main content, repeated on every page the content occupies. The chain continues with the main content. |

- The main content supports paging. The header and the footer do not: each of them must fit entirely on every page, otherwise a `DocumentLayoutException` is thrown.
- Elements placed in the chain before the method wrap both the header (or footer) and the main content. Elements placed after it affect only the main content.
- Both methods can be chained together, e.g. `.RepeatingHeader(...).RepeatingFooter(...)`.


## Example

A typical use-case for this method is to render a table that spans multiple pages, with a consistent caption or header on each page.
In this example, the header shows a different caption on the following pages, using [ShowOnlyFirstOccurrence](/api-reference/show-once) and [SkipFirstOccurrence](/api-reference/skip-once).
`Background` and `Padding` are placed before `RepeatingHeader`, so they wrap both the header and the main content; `PaddingTop` is placed after it, so it affects only the main content.

<<< @/snippets/repeating-header-footer/example.cs{4,8,9}

<div class="example-pair">
<div>

#### Page 1

![A light grey box with the bold header 'Customer Instructions:' followed by the first part of the gift-wrapping instructions.](/api-reference/repeating-header-footer-0.webp){.example}

</div>
<div>

#### Page 2

![The same light grey box on the next page with the bold header 'Customer Instructions [continued]:' followed by the rest of the instructions.](/api-reference/repeating-header-footer-1.webp){.example}

</div>
</div>


::: info Obsolete API in 2026.12
| Obsolete                                                                                                                                                       | Use instead                                                                                                       |
|----------------------------------------------------------------------------------------------------------------------------------------------------------------|-------------------------------------------------------------------------------------------------------------------|
| `container.Decoration(decoration => { decoration.Before().Text("Header"); decoration.Content().Text("Content"); decoration.After().Text("Footer"); })` | `container.RepeatingHeader(header => header.Text("Header")).RepeatingFooter(footer => footer.Text("Footer")).Text("Content")` |
| `container.ShowOnce()`                                                                                                                                         | `container.ShowOnlyFirstOccurrence()`                                                                             |
| `container.SkipOnce()`                                                                                                                                         | `container.SkipFirstOccurrence()`                                                                                 |
:::
