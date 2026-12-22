---
outline: false
---

# Background

Fills the space behind the content with a solid color or a gradient.

<!--@include: tip-color.md-->


## Solid color

The color can be given as a HEX code or taken from the predefined palette:

```csharp
.Background("#00FF00")
.Background(Colors.Green.Lighten2)
```

The order of methods matters: padding is colored only when it comes after the background.

<<< @/snippets/background/solid-color.cs

![Two blue boxes: a wide one with space around its text, and a narrower one that ends right at the letters.](/api-reference/background-solid.webp){.example}

The background covers the full available width, even when the text is narrower. To limit it, call an [alignment](/api-reference/alignment.md) method first.

Use [PageColor](/api-reference/page/settings.md#page-color) for a whole page and [BackgroundColor](/api-reference/text/text-style.md#background-color) for selected words.


## Gradient

`BackgroundLinearGradient` blends two or more colors, spread evenly.

The first argument is the angle in degrees, measured clockwise: 0 runs from left to right, 90 from top to bottom. The second is an array of colors.

<<< @/snippets/background/gradient.cs{9}

![Three squares that change from light blue to navy: from left to right, diagonally, and from top to bottom.](/api-reference/background-gradient.webp){.example}


## Rounded corners

::: tip
Place `CornerRadius` right next to `Background`, in any order. See [Rounded corners](/api-reference/rounded-corners.md) for examples.
:::
