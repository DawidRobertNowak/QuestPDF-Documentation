---
outline: false
---

# Conditional formatting

In many reports, the appearance of content depends on the data itself.
A financial summary may highlight losses in red, a monitoring report may flag measurements that exceed a threshold, and a scorecard may color-code performance levels.

Because QuestPDF describes documents with plain C# code, such formatting rules are just ordinary methods that inspect a value and apply the appropriate styles.

For a single condition, the `StyleIf` method is enough. See [Content styling](/concepts/code-patterns/content-styling.md#conditional-style) for an example.


## Data model

In the example below, the report shows by how many percent the sales of each product changed:

<<< @/snippets/conditional-formatting/model.cs

<<< @/snippets/conditional-formatting/data.cs


## Styling rules

A rule is a method that receives a container along with the value, and returns it with the right style. The one below highlights only changes greater than 5% in either direction, and leaves the other cells as they are:

<<< @/snippets/conditional-formatting/rule.cs{3,8}

The `DefaultTextStyle` method applies the text style to everything inside the cell.


<div id="composition"></div>

## Example

Both columns with changes use the same rule:

<<< @/snippets/conditional-formatting/example.cs{27}

![A table with four products and their sales change in a month and a year. Increases above 5% are green, decreases below -5% are red, and the other values have no highlight.](/patterns-and-practices/dynamic-composition-value-based-styling.webp){.example}

The highlight is placed before the regular cell style, so its background also covers the padding.
