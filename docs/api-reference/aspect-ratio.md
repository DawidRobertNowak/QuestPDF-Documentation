---
outline: false
---


# Aspect ratio

Constrains its content to maintain a given width-to-height ratio.
The ratio is the width divided by the height.

Specify the ratio either as a number or as a division of two numbers:

```csharp
.AspectRatio(0.5f)      // a number
.AspectRatio(16f / 9f)  // a division of floating-point numbers
```

Note the `f` suffix: without it, `16 / 9` is an integer division equal to `1`.


## Example

By default, the content takes the full available width and its height follows from the ratio, so the three row items below have the same width but different heights.

<<< @/snippets/aspect-ratio/example.cs{7,12,17}

![Three grey boxes of the same width side by side: a square marked 1:1, a lower box marked 4:3, and the lowest box marked 16:9.](/api-reference/aspect-ratio.webp){.example}


## Fitting options

The second argument decides how the content fills the available space:

| Option                          | Description                                                                           |
|---------------------------------|---------------------------------------------------------------------------------------|
| AspectRatioOption.**FitWidth**  | Fills the available width. The default option.                                        |
| AspectRatioOption.**FitHeight** | Fills the available height.                                                           |
| AspectRatioOption.**Contain**   | Fits within the available area: fills either its width or its height, whichever is reached first. |

<!--@include: tip-layout-constraints.md-->


## Fitting into a fixed area

The following example places content of two different ratios in two square frames, 150 points on each side.
With the `Contain` option, the 2:1 content fills the width of its frame, while the 1:2 content fills the height.
The content is placed in the top-left corner of the available space. To center it, use `AlignCenter` and `AlignMiddle`.

<<< @/snippets/aspect-ratio/contain-example.cs{10,18}

![Two square frames side by side: in the first, a grey box marked 2:1 fills the full width and half the height; in the second, a grey box marked 1:2 fills the full height and half the width.](/api-reference/aspect-ratio-contain.webp){.example}


::: info Obsolete API in 2026.12
| Obsolete                                                  | Use instead                                               |
|-----------------------------------------------------------|-----------------------------------------------------------|
| `container.AspectRatio(1f, AspectRatioOption.FitArea)`    | `container.AspectRatio(1f, AspectRatioOption.Contain)`    |
:::
