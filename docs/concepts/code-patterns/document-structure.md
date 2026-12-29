---
outline: false
---

# Document structure

Organizing your code effectively is crucial for maintainability and readability.
A recommended approach is to encapsulate the document generation within a single class, and divide it into well-named private methods.

This pattern separates the overall structure from the implementation details of individual sections, making your code more modular as the document grows in complexity.


## Example

`Compose` takes a method and places its content inside the container. In the example below, `CreateDocument` reads like a table of contents, while each section is described separately and can take any number of pages:

<<< @/snippets/code-pattern-document-structure/example.cs{13,15,17,20}

<div class="sheets">

![Page 1: the title 'Annual report' in the center.](/patterns-and-practices/code-pattern-document-structure-0.webp){.example}
![Page 2: the section 'Summary' on a blue background.](/patterns-and-practices/code-pattern-document-structure-1.webp){.example}

</div>
<div class="sheets">

![Page 3: the beginning of the section 'Details', with the parts 'Winter' and 'Spring'.](/patterns-and-practices/code-pattern-document-structure-2.webp){.example}
![Page 4: the rest of the section 'Details', with the parts 'Summer' and 'Autumn'.](/patterns-and-practices/code-pattern-document-structure-3.webp){.example}

</div>

The class can then be used anywhere in the project:

```csharp
new AnnualReport()
    .CreateDocument()
    .GeneratePdf("annual-report.pdf");
```


## Parameters

To reuse one method with different data, call it inside a lambda expression:

<<< @/snippets/code-pattern-document-structure/parameters.cs{4,7}

![Two addresses side by side: 'From', 12 Long Street, Kraków and 'To', 5 Garden Square, London.](/patterns-and-practices/code-pattern-document-structure-parameters.webp){.example}


::: info Obsolete API in 2026.12
| Obsolete                     | Use instead                  |
|------------------------------|------------------------------|
| `container.Element(Summary)` | `container.Compose(Summary)` |
:::
