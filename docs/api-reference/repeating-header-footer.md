---
outline: false
---


# Repeating header and footer

Draws a header above and a footer below the main content, repeated on every page it spans.

To place them at the top and bottom of the page instead, use the [page slots](/api-reference/page/slots).


## API

| Method              | Position               |
|---------------------|------------------------|
| **RepeatingHeader** | Above the main content |
| **RepeatingFooter** | Below the main content |

- The main content supports paging. The header and the footer do not: each of them must fit entirely on every page, otherwise a `DocumentLayoutException` is thrown.
- Elements placed in the chain before the method wrap both the header (or footer) and the main content. Those placed after it affect only the latter.
- Both methods can be chained together, e.g. `.RepeatingHeader(...).RepeatingFooter(...)`.


## Example

A typical use-case for this method is to render a table that spans multiple pages, with a consistent caption or header on each page.
In the example below, the header uses `ShowOnlyFirstOccurrence` and `SkipFirstOccurrence` to show a different caption from the second page on.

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
| `container.ShowOnce()`                                                                                                                                         | `container.ShowOnlyFirstOccurrence()`                                                                             |
| `container.SkipOnce()`                                                                                                                                         | `container.SkipFirstOccurrence()`                                                                                 |

Obsolete:

```csharp
container.Decoration(decoration =>
{
    decoration.Before().Text("Header");
    decoration.Content().Text("Content");
    decoration.After().Text("Footer");
});
```

Use instead:

```csharp
container
    .RepeatingHeader(header => header.Text("Header"))
    .RepeatingFooter(footer => footer.Text("Footer"))
    .Text("Content");
```
:::
