---
outline: false
---

# Configurable tables

Sometimes not only the data but also the structure of a document is determined at runtime.
Typical examples include user-configurable reports where each customer selects which columns to display, report templates stored in a database, or generic export features.

Because the QuestPDF Fluent API is executed as ordinary C# code, table columns, headers and cells can all be generated with loops based on an external configuration.


## Report configuration

Each column is described by the name of the property that provides cell values, its header text and an optional width:

<<< @/snippets/configurable-tables/model.cs

For this example, the configuration is defined directly in code. In a real application, it could just as well be deserialized from JSON, loaded from a database, or built from user preferences.

<<< @/snippets/configurable-tables/configuration.cs

The row data is kept as dictionaries rather than a fixed class, so cell values can be accessed by property name:

<<< @/snippets/configurable-tables/rows.cs


## Composition

The table is generated entirely from the configuration. Each of its parts is created with a loop over the same list:

<<< @/snippets/configurable-tables/example.cs{5,16,22}

![A table with three columns: Product, In stock and Price, and three products.](/patterns-and-practices/dynamic-composition-runtime-columns.webp){.example}

Columns with a width are fixed, and the others share the remaining space.


## Different configuration

A new configuration creates a different table, without any changes in the layout code. The one below selects only two columns, in another order and with other headers:

<<< @/snippets/configurable-tables/selected.cs

![The same three products in a table with two columns: Items and Name.](/patterns-and-practices/dynamic-composition-runtime-columns-selected.webp){.example}

::: danger
Check configurations that come from users. An empty list of columns, or widths that do not fit on the page, throw an exception.
:::
