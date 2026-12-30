---
outline: false
---

# Mixed content blocks

Many documents are not designed as fixed layouts but rather as sequences of content blocks: headings, paragraphs, images, quotes, and so on.
The exact order and number of blocks is usually known only at runtime, for example when the content is loaded from a database, a CMS, or provided by the end-user.

Because QuestPDF describes documents with plain C# code, this scenario does not require any special API.
You can model the content as a simple class hierarchy and use pattern matching to translate each block into its visual representation.


## Data model

Each type of block holds only the data, without any styling:

<<< @/snippets/content-blocks/model.cs

In a real application, the list of blocks would likely be built from external data. For this example, it is created in code:

<<< @/snippets/content-blocks/data.cs


<div id="block-composition"></div>

## Composition

One method describes how each type looks:

<<< @/snippets/content-blocks/block.cs{5,9,13}

The exception at the end is intentional. When a new type is added to the model but not to this method, the generation fails immediately instead of silently skipping the content.


<div id="usage"></div>

## Example

The document itself is only a loop that places the blocks one below another:

<<< @/snippets/content-blocks/example.cs{5,6}

![A document made of five blocks: a heading, a paragraph, a quote in italics with a blue line on the left, another heading and a paragraph.](/patterns-and-practices/dynamic-composition-content-blocks.webp){.example}
