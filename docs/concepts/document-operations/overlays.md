---
outline: false
---

# Overlays and underlays

The `AddOverlay` method draws pages of another file on top of the document, so they may cover its content. With `AddUnderlay`, they are placed beneath it instead. To learn how to load and save files, see [Loading and saving](/concepts/document-operations/loading-and-saving.md).

In the example below, the same watermark is added in both ways:

<<< @/snippets/document-operation/overlay.cs{4,10}

<div class="sheets">

![The overlay: the large word DRAFT, written diagonally across the page, covers a part of the text.](/patterns-and-practices/document-operation-overlay.webp){.example}
![The underlay: the same word is behind the text, which can be read in full.](/patterns-and-practices/document-operation-underlay.webp){.example}

</div>

A file with a single page, such as this watermark, is repeated on the entire document. Pages of a longer file are used one after another, each only once.

::: tip
To keep the text readable under an overlay, use a semi-transparent color in the watermark. An underlay is not visible behind images and filled backgrounds.
:::


## Configuration options

To decide which pages are covered, use `DocumentOverlay`. In the example below, the watermark is omitted on the first page:

<<< @/snippets/document-operation/overlay-options.cs{3,6}

::: warning
All pages listed in `TargetPages` must exist. The example above throws an exception when the document has only one page.
:::

<llm-only>

When the number of pages is not known, use `TargetPages = "1-z,x1"`. It also selects all pages except the first, and works for a document with a single page.

</llm-only>

| Option                   | Description                                                                                  |
|--------------------------|----------------------------------------------------------------------------------------------|
| **FilePath**             | Path to the file with the overlay.                                                           |
| **FileContent**          | The overlay as a byte array, instead of the path.                                            |
| **TargetPages**          | Which pages of the result are covered, including merged ones. All by default.                |
| **SourcePages**          | Which pages of the overlay file are used, one after another. All by default.                 |
| **RepeatingSourcePages** | Which pages of the overlay file are repeated, after those from `SourcePages`.                |
| **Password**             | Required when the overlay file is [protected](/concepts/document-operations/security.md).      |

Pages are written in the format described in [Page selection](/concepts/document-operations/page-selection.md).


::: info Obsolete API in 2027.1
| Obsolete                      | Use instead                             |
|-------------------------------|-----------------------------------------|
| `OverlayFile`, `UnderlayFile` | `AddOverlay`, `AddUnderlay` (see below) |
| `LayerConfiguration`          | `DocumentOverlay`                       |
| `RepeatSourcePages`           | `RepeatingSourcePages`                  |

Without `SourcePages`, the obsolete methods applied a single-page file only to the first page of the document, while the new ones repeat it on all pages. To keep the previous result, set `SourcePages = "1-z"`.
:::
