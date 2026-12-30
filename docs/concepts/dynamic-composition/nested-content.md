---
outline: false
---

# Nested content

Hierarchical data appears in many documents: product category trees, organization structures, tables of contents, nested bills of materials, and so on.
Such structures usually have an arbitrary depth that is known only at runtime.

Because QuestPDF layouts are composed with ordinary C# methods, rendering a tree is as simple as writing a method that calls itself for each child node.


## Data model

Each node holds its own data and a list of child nodes:

<<< @/snippets/nested-content/model.cs

In the example below, a category may contain other categories:

<<< @/snippets/nested-content/data.cs


## Composition

The method places the name of the current node, and then calls itself for every child:

<<< @/snippets/nested-content/tree.cs{8,9}

The indentation is added inside the parent, so it grows with each level.


<div id="usage"></div>

## Example

To create the whole tree, call the method with the root node:

<<< @/snippets/nested-content/example.cs

![A tree of product categories. Each level is moved further to the right: All products, Electronics, Computers, Laptops.](/patterns-and-practices/dynamic-composition-recursive-content.webp){.example}

Large trees flow naturally across multiple pages.

::: danger
Each level leaves less space for the text. In a very deep tree, words are first broken into single letters, and when even those do not fit, an exception is thrown.
:::
