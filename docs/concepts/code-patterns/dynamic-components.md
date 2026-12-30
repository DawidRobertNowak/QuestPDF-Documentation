---
outline: false
---

# Dynamic components

Dynamic components provide a powerful way to generate conditional or varying content on each page of your PDF document.
Unlike standard components that render once for the entire document, dynamic components' `Compose` method is invoked separately for each page where the component appears.

This page-specific rendering gives you access to crucial context information like the current page number, total page count, and available space.

To only show or hide content on selected pages, use the simpler [ShowIf](/api-reference/show-if.md) method. When nothing depends on the page, an ordinary [component](/concepts/code-patterns/components.md) is enough.


<div id="alternating-side-of-page-numbers"></div>

## Page numbers on alternating sides

The `context` argument describes the current page. In the example below, odd pages have the number on the right, as in a book. Even pages keep the default position on the left:

<<< @/snippets/code-pattern-dynamic-components/page-number.cs{5,10}

`CreateElement` prepares the content of this page. `HasMoreContent` tells whether the component continues on the next one.


<div id="progressbar"></div>

## Progress bar

The total number of pages and the available width are enough to show how much of the document has been read:

<<< @/snippets/code-pattern-dynamic-components/progress-bar.cs{5,12}

The `Dynamic` method places a component in the document. The header and footer below use both examples:

<<< @/snippets/code-pattern-dynamic-components/simple-example.cs{1,14}

<div class="sheets">

![Page 1: a short progress bar at the top and the number on the right.](/patterns-and-practices/code-pattern-dynamic-component-simple-0.webp){.example}
![Page 2: the bar filled in half and the number on the left.](/patterns-and-practices/code-pattern-dynamic-component-simple-1.webp){.example}

</div>
<div class="sheets">

![Page 3: a longer bar and the number on the right.](/patterns-and-practices/code-pattern-dynamic-component-simple-2.webp){.example}
![Page 4: the bar fully filled and the number on the left.](/patterns-and-practices/code-pattern-dynamic-component-simple-3.webp){.example}

</div>


## Table with per-page subtotals

A component that continues on the next page needs to remember where it stopped. The `State` property stores this information. In the example below, it is the number of rows that have already been shown. Each page is created in four steps:

1. Measure the header and footer.
2. Add rows until the next one does not fit.
3. Create the footer again, this time with the correct subtotal.
4. Remember in `State` how many rows have been shown.

<<< @/snippets/code-pattern-dynamic-components/subtotals-component.cs{6,21,38,53 cs fold}

The size of an element is measured without any limits, so `CreateRow` sets the width first. Otherwise, long text would be treated as a single line.

<<< @/snippets/code-pattern-dynamic-components/subtotals-example.cs{6}

<div class="sheets">

![Page 1: products from 1 to 11 with the subtotal $110.](/patterns-and-practices/code-pattern-dynamic-component-subtotals-0.webp){.example}
![Page 2: products from 12 to 16 with the subtotal $50.](/patterns-and-practices/code-pattern-dynamic-component-subtotals-1.webp){.example}

</div>

::: warning
The library may call `Compose` several times for the same page, and restores only `State` in between. If you count the rows in an ordinary field, some of them disappear without an exception.
:::

::: danger
Make sure that each row fits on an empty page. With a taller one, the generation never ends.
:::
