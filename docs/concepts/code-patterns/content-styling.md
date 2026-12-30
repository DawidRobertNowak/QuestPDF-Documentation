---
outline: false
---

# Content styling

When designing PDF documents, many elements often share similar styles.
Instead of repeating styling code for each element, encapsulating the styling logic into reusable functions can improve maintainability and readability.


## Reusable style

The `Style` method applies a function that receives a container and returns it with the style added. In the example below, one function describes the header cells and another the regular ones:

<<< @/snippets/code-pattern-content-styling/example.cs{18,19,24,25}

![A table with the bold headers 'Product' and 'In stock' on a blue background, and three products separated by thin lines.](/patterns-and-practices/code-pattern-content-styling.webp){.example}


## Conditional style

The `StyleIf` method applies a style only when the condition is met, without breaking the chain of methods. In the example below, it marks the products that are out of stock:

<<< @/snippets/code-pattern-content-styling/conditional.cs{25,30 cs fold}

![The same table, with the row of the product that has 0 items in stock on a red background.](/patterns-and-practices/code-pattern-content-styling-conditional.webp){.example}

See [Conditional formatting](/concepts/dynamic-composition/conditional-formatting.md) for other options.

When the same style is needed in many documents, turn it into an [extension method](/concepts/code-patterns/extension-methods.md).


::: info Obsolete API in 2026.12
| Obsolete                       | Use instead                  |
|--------------------------------|------------------------------|
| `container.Element(CellStyle)` | `container.Style(CellStyle)` |
:::
