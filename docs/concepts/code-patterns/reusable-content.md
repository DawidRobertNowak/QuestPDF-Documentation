---
outline: false
---

# Reusable content

When the same fragment appears in a document several times, copying it makes every later change slower and easier to get wrong.
QuestPDF layouts are composed with ordinary C# code, so you can write it once and use it in many places.


## Which pattern to choose

Start with the simplest pattern, and move down the table only when it is not enough:

| Pattern                                                             | Use it for                                          | Available in       |
|---------------------------------------------------------------------|-----------------------------------------------------|--------------------|
| [Local helpers](/concepts/code-patterns/local-helpers.md)           | A small fragment repeated a few times               | One method         |
| [Content styling](/concepts/code-patterns/content-styling.md)       | The same look of many elements                      | One method or class |
| [Document structure](/concepts/code-patterns/document-structure.md) | Sections of a longer document                       | One class          |
| [Extension methods](/concepts/code-patterns/extension-methods.md)   | Your own methods, called like the built-in ones     | The whole project  |
| [Components](/concepts/code-patterns/components.md)                 | Larger fragments with their own data and options    | The whole project  |

These patterns can be combined. For example, a component can use local helpers inside.


## When content depends on the page

All the patterns above are simple, and their purpose is to shorten the code.

[Dynamic components](/concepts/code-patterns/dynamic-components.md) are more difficult, but they make it possible to create content that is different on each page, such as a subtotal of the rows visible there. Use them only when simpler methods, for example [ShowIf](/api-reference/show-if.md), are not enough.
