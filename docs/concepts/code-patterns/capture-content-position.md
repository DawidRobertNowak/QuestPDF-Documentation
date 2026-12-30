---
outline: false
---

# Capture content position

When generating PDF documents, you sometimes need to create elements that depend on the position of other content already placed in the document.

The `CaptureContentPosition` method observes the rendering process of your content and captures its precise position and size on each page.
You can then use this data in a [dynamic component](/concepts/code-patterns/dynamic-components.md) to place other elements exactly where you need them.


<div id="example"></div>

## Capturing position

Give the content a name, which can be used many times. In the example below, each corrected word is followed by an invisible marker called `change`:

<<< @/snippets/code-pattern-capture-position/example.cs{1,17}

![A paragraph with two highlighted words and a short blue bar in the margin next to each of their lines.](/patterns-and-practices/code-pattern-element-position-locator.webp){.example}

The marker follows the word, because one placed before it may stay at the end of the previous line.


<div id="generating-dependent-content"></div>

## Using captured position

`GetContentCapturedPositions` returns all positions with the given name, also from other pages. The component below selects those from the current page and draws a bar next to each of them:

<<< @/snippets/code-pattern-capture-position/component.cs{6,7,18,20}

Each position has the following properties:

| Property            | Description                                       |
|---------------------|---------------------------------------------------|
| **PageNumber**      | On which page the content is.                     |
| **X**, **Y**        | Distance from the left and top edge of the page.  |
| **Width**, **Height** | Size of the captured area.                      |

The component is placed in `page.Background()`, which starts in the corner of the page, so `X` and `Y` can be used without any calculations.

::: danger
The document is processed twice, and during the first pass the list may be empty or incomplete. Reading an element without checking if it exists, for example with `First()`, throws an exception.
:::
