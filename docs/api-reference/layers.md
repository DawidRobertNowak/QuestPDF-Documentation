# Layers

The Layers element adds content either underneath (as a background) or on top of (as a watermark) the main content.

The main layer supports paging, can span multiple pages, and determines the container's target length.
Additional layers are repeated as long as the main content continues: a layer that fits on a page is drawn again on every page, and a longer layer continues on the next page and then starts again from the beginning. To draw content on every page of the document, use the page's [Background slot](/api-reference/page/slots.md#background-slot) or [Foreground slot](/api-reference/page/slots.md#foreground-slot) instead.

| Method           | Description                                      |
|------------------|--------------------------------------------------|
| **PrimaryLayer** | Sets the primary content for the container.      |
| **Layer**        | Specifies an additional layer for the container. |

::: warning
Exactly one `PrimaryLayer` must be defined.
:::

::: tip
The order of code execution determines the drawing order:
- If the layer is defined before the primary layer, it's drawn underneath the primary content (as a background).
- If defined after the primary layer, it's drawn in front of the primary content (as a watermark).
:::


### Example

A common use-case for this element is to add background content behind the main content.

<<< @/snippets/layers/example.cs{7,9,11}

![A business card with a photo of a rocky coast as the background, and the company name and slogan drawn on top of it.](/api-reference/layers.webp){.example}


### BackgroundLayer and ForegroundLayer

To add a layer underneath or on top of the main content without the `Layers` element, use the `BackgroundLayer` and `ForegroundLayer` methods.

| Method              | Description                                                                              |
|---------------------|------------------------------------------------------------------------------------------|
| **BackgroundLayer** | Draws content underneath the main content. The chain continues with the main content.   |
| **ForegroundLayer** | Draws content on top of the main content. The chain continues with the main content.    |

The example above, written with `BackgroundLayer`, produces the same result:

<<< @/snippets/layers/background-layer-example.cs{7}

A common use-case for `ForegroundLayer` is a watermark:

<<< @/snippets/layers/foreground-layer-example.cs{2}

![Meeting notes with a large, semi-transparent red "DRAFT" watermark drawn on top of the text.](/api-reference/layers-foreground.webp){.example}


::: info Obsolete API in 2026.12
| Obsolete                                                            | Use instead                                              |
|---------------------------------------------------------------------|----------------------------------------------------------|
| `container.Image("Resources/card-background.jpg").FitUnproportionally()` | `container.Image("Resources/card-background.jpg").Stretch()` |
:::
