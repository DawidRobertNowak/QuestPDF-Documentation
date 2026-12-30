---
outline: false
---

# Document structure

Organizing your code effectively is crucial for maintainability and readability.
A recommended approach is to encapsulate the document generation within a single class, and divide it into well-named private methods.

This pattern separates the overall structure from the details of individual sections. The main method reads like a table of contents, so moving or removing a section does not require searching through the whole code.


## Example

`Compose` takes a method and places its content inside the container. Each section can take any number of pages:

<<< @/snippets/code-pattern-document-structure/example.cs{13,15,17,20 cs fold}

<div class="sheets">

![Page 1: the title 'Multi-section report'.](/patterns-and-practices/code-pattern-document-structure-0.webp){.example}
![Page 2: the red section with a header, a text and six boxes.](/patterns-and-practices/code-pattern-document-structure-1.webp){.example}

</div>
<div class="sheets">

![Page 3: the green section with a header, a text and six boxes.](/patterns-and-practices/code-pattern-document-structure-2.webp){.example}
![Page 4: the rest of the green section, six more boxes.](/patterns-and-practices/code-pattern-document-structure-3.webp){.example}

</div>

The class can then be used anywhere in the project:

```csharp
new MultiSectionReport()
    .CreateDocument()
    .GeneratePdf("report.pdf");
```


## Parameters

Sections with the same layout can share one method that receives the differences as parameters, here the name, color and number of boxes:

<<< @/snippets/code-pattern-document-structure/parameters-method.cs{2}

To pass the values, call the method inside a lambda expression. The red and green sections stay in the document, and each new one takes only a few lines:

<<< @/snippets/code-pattern-document-structure/parameters-content.cs{9,11}

The first four pages stay the same, followed by the new ones:

<div class="document-window" tabindex="0" role="region" aria-label="Pages of the report">

![Page 1: the title.](/patterns-and-practices/code-pattern-document-structure-0.webp){.example}
![Page 2: the red section.](/patterns-and-practices/code-pattern-document-structure-1.webp){.example}
![Page 3: the green section.](/patterns-and-practices/code-pattern-document-structure-2.webp){.example}
![Page 4: the rest of the green section.](/patterns-and-practices/code-pattern-document-structure-3.webp){.example}
![Page 5: the blue section with six boxes.](/patterns-and-practices/code-pattern-document-structure-parameters-4.webp){.example .start}
![Page 6: the yellow section with three boxes.](/patterns-and-practices/code-pattern-document-structure-parameters-5.webp){.example}

</div>


When a section is needed in many documents, turn it into a [component](/concepts/code-patterns/components.md).


::: info Obsolete API in 2026.12
| Obsolete                       | Use instead                    |
|--------------------------------|--------------------------------|
| `container.Element(TitlePage)` | `container.Compose(TitlePage)` |
:::
