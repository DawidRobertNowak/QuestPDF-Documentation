---
outline: false
---

# Extension methods

When you find yourself implementing the same styling or content patterns repeatedly across different documents, extension methods offer the perfect solution.
They allow you to define your styling once and reuse it throughout your codebase, ensuring visual consistency while reducing duplication.


## Defining extension methods

The example below adds two custom methods, which are not part of the library. The returned type decides what can follow them:

- `LabelCell` places the text on its own and returns nothing.
- `ValueCell` returns an empty cell with the style applied, so any content can be added next.

<<< @/snippets/code-pattern-extension-methods/methods.cs{3,11}


## Using extension methods

Your own methods are called in the same way as the built-in ones:

<<< @/snippets/code-pattern-extension-methods/example.cs{9,10,12,13,15,16}

![A table with three rows. The labels Product, Price and Color are bold on a gray background, next to the values: Desk lamp, $39.90 and a blue rectangle.](/patterns-and-practices/code-pattern-extension-methods.webp){.example}

When the style is needed in one document only, a local function is enough. See [Content styling](/concepts/code-patterns/content-styling.md) for examples.
