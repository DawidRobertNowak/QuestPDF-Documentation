---
outline: false
---

# Local helpers

When building complex document layouts, you might find yourself repeating similar code structures.
C# local functions offer an elegant solution to this challenge, allowing you to encapsulate reusable layout logic directly within your document generation method.

This approach keeps related code together, without polluting the class with single-use methods. A local function can also use the surrounding variables, such as `column` in the example below, so they do not have to be passed as arguments.

<<< @/snippets/code-pattern-local-helpers/example.cs{11-13,15}

![Business details: a phone number, an email address and a website, each with an icon on the left.](/patterns-and-practices/code-pattern-local-helpers.webp){.example}

When the same layout is needed in many places of the document, use a [method with parameters](/concepts/code-patterns/document-structure.md#parameters) instead.
