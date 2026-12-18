# Layers

Adds elements either underneath the main content (as a background) or on top of it (as a watermark).

The main layer supports paging and determines the container's target length.
Additional layers are repeated until the main content ends: one that fits on a single page is redrawn on each, and a longer one flows across several before starting from the beginning. To draw something on every page of the document, use the [Background](/api-reference/page/slots.md#background-slot) or [Foreground](/api-reference/page/slots.md#foreground-slot) slot instead.

| Method           | Description                                      |
|------------------|--------------------------------------------------|
| **PrimaryLayer** | Sets the primary content for the container.      |
| **Layer**        | Specifies an additional layer for the container. |

::: warning
Exactly one `PrimaryLayer` must be defined.
:::

::: tip
Layers are drawn in the order of code execution:
- A layer defined before `PrimaryLayer` appears underneath the main content.
- One defined after it appears on top.
:::


### Example

A common use-case for this element is a background behind the main content.

<<< @/snippets/layers/example.cs{7,9,11}

![A business card with a photo of a rocky coast as the background, and the company name and slogan drawn on top of it.](/api-reference/layers.webp){.example}


### BackgroundLayer and ForegroundLayer

To add a single layer without the `Layers` element, use one of the methods below. The chain then continues with the main content.

| Method              | Position of the layer       |
|---------------------|-----------------------------|
| **BackgroundLayer** | Underneath the main content |
| **ForegroundLayer** | On top of the main content  |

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
