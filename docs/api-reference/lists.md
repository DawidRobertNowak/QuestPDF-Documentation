# Ordered and bullet lists

Lists are an essential part of structured documents, helping to present information in an organized and easy-to-read format. 
In QuestPDF, they can be built with the `Column` and `Row` elements, with or without numbering, with custom styling and nesting.


## Unordered list

In an unordered list, the sequence of items does not matter. 
To create one, prepend each item with an image, such as a bullet point icon.

<<< @/snippets/list/bulletpoint-example.cs{7,9-11}

![A bullet list of seven items, Item 1 to Item 7, each preceded by a double-chevron bullet icon.](/api-reference/list-unordered.webp){.example}


::: info Obsolete API in 2026.12
| Obsolete                | Use instead          |
|-------------------------|----------------------|
| `row.ConstantItem(26)`  | `row.FixedItem(26)`  |
| `row.RelativeItem()`    | `row.FlexItem()`     |
:::


## Ordered list

In an ordered list, items follow a specific sequence. 
To create one, prepend each item with a number.

<<< @/snippets/list/ordered-example.cs{16,18-19}

![A numbered list of five sentences; the longer sentences wrap onto a second line that stays aligned with the first line of text, to the right of the numbers.](/api-reference/list-ordered.webp){.example}


## Nested lists

Nested lists structure items hierarchically, with sub-items under the main entries. 
They can be implemented by adjusting indentation levels or, for dynamic data, by using [recursive functions](/concepts/dynamic-composition/nested-content.md).

The example uses a local helper function, `AddListItem`, whose first argument is the nesting level.

<<< @/snippets/list/nested.cs{11-13,15-17,19,25}

![A blue heading 'Algorithm: Checking if a Number is Prime' followed by a three-level list: numbered steps 1 to 3, lettered sub-items a) and b), and dash sub-items at the second and third levels.](/api-reference/list-nested.webp){.example}
