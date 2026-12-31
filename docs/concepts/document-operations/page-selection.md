---
outline: false
---

# Page selection

Pages of an existing PDF file can be extracted, removed or reordered. To learn how to load and save files, see [Loading and saving](/concepts/document-operations/loading-and-saving.md).

To use only some pages, provide them in the desired order:

<<< @/snippets/document-operation/take-pages.cs{2}


<div id="page-range-format"></div>

The same format is used in all operations where pages are selected, for example when [merging files](/concepts/document-operations/merging.md):

| Example         | Selected pages                                                |
|-----------------|---------------------------------------------------------------|
| `1,6,4`         | 1, 6 and 4, in this order                                     |
| `3-7`           | From 3 to 7                                                   |
| `7-3`           | From 7 to 3, in descending order                              |
| `z`             | The last one                                                  |
| `r2`            | The second from the end                                       |
| `r3-r1`         | The last three                                                |
| `1-z`           | All                                                           |
| `z-1`           | All, in descending order                                      |
| `1-10,x3-4`     | From 1 to 10, without 3 and 4                                 |
| `1-z:odd`       | Every second one, starting from the first in the range        |
| `1-z:even`      | Every second one, starting from the second in the range       |

A number higher than the last page throws an exception.


::: info Obsolete API in 2027.1
| Obsolete           | Use instead            |
|--------------------|------------------------|
| `TakePages("1-3")` | `Load("a.pdf", "1-3")` |
:::
