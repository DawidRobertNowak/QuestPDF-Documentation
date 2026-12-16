---
outline: false
---


# Multi Column Layout

A multi-column layout arranges content into vertical columns, similar to newspaper or magazine formatting. 
This approach optimizes horizontal space and enhances readability, especially for wide containers or screens. 

::: warning
Multi-column layouts require significant computational resources, which may impact performance.
:::


## Example

**The Content() method** provides access to the container where your primary content will be distributed across multiple columns.
This container serves as the main content area for your multi-column layout and supports all available layout elements.

**The Columns() method** defines the number of vertical columns in your layout. 
This setting establishes the basic structure of the grid layout.

**The Spacing() method** configures the horizontal space between adjacent columns. 
This setting affects the visual presentation of your column arrangement. 
Positive values increase separation between columns, while negative values may cause overlap (though this is rarely desirable).

<<< @/snippets/multi-column/example.cs

![Three columns of justified Lorem Ipsum paragraphs with grey image placeholders labeled Image 1, Image 2 and Image 3; the content flows from the bottom of each column to the top of the next.](/api-reference/multicolumn-example.webp){.example}


::: info Obsolete API in 2026.12
| Obsolete                                  | Use instead                    |
|-------------------------------------------|--------------------------------|
| `multiColumn.Spacing(5, Unit.Millimetre)` | `multiColumn.Spacing(5.Mm())`  |
:::


## Spacer

Use the Spacer approach to create a visual break between content sections, improving readability and aesthetics.
The container's dimensions are determined by the height of the columns and the configured spacing. 
It supports all available layout elements.

<<< @/snippets/multi-column/spacer-example.cs{6-10}

![Two columns of justified Lorem Ipsum paragraphs separated by a vertical grey line centered in the 50-point gap; the third paragraph starts at the bottom of the left column and continues at the top of the right one.](/api-reference/multicolumn-spacer.webp){.example}



## Balance height

The BalanceHeight() method controls how content is distributed across columns. 
This feature helps create a more aesthetically pleasing and professional layout by ensuring columns have similar heights.

<<< @/snippets/multi-column/balance-height-with-example.cs{4}


When BalanceHeight is disabled, the layout occupies the entire vertical space, often leaving the last column shorter or empty if there is less content to fill it. When it is enabled, the layout engine distributes elements so that each column ends up with approximately the same height.

<div class="example-pair">
<div>

#### BalanceHeight disabled

![Five Lorem Ipsum paragraphs in two columns: the left column fills almost the whole page height, the right column ends much higher.](/api-reference/multicolumn-balance-height-without.webp){.example}

</div>
<div>

#### BalanceHeight enabled

![The same five paragraphs with BalanceHeight: both columns end at about the same height, roughly two-thirds down the page, leaving the bottom empty.](/api-reference/multicolumn-balance-height-with.webp){.example}

</div>
</div>
