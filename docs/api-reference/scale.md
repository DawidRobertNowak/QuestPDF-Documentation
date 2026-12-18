---
outline: false
---


# Scale

Enlarges or reduces its content, including text, images and padding.
Use `Scale` to set the factor yourself, or `ScaleToFit` to let the library find one that fits the available space.

| Method              | What is scaled                                                      |
|---------------------|---------------------------------------------------------------------|
| **Scale**           | Width and height proportionally                                     |
| **ScaleHorizontal** | Width                                                               |
| **ScaleVertical**   | Height                                                              |
|                     |                                                                     |
| **ScaleToFit**      | Width and height proportionally, only if content does not fit       |


## Scale by a factor

To resize content, pass a factor to the `Scale` method: 2 makes it twice as large, and 0.5 makes it half the size.
`ScaleHorizontal` and `ScaleVertical` change only one dimension, so the proportions are lost and the content looks stretched or squeezed.

In the example below, the first box keeps its original size, the second is larger overall, the third is only wider, and the last is only taller.

<<< @/snippets/scale/example.cs{15,22,29}

![Four grey boxes with the text 'Sample text', one below another: in the original size, enlarged proportionally, stretched horizontally and stretched vertically.](/api-reference/scale.webp){.example}

<br>

The available space does not change, so enlarged text wraps after fewer words.
An image that fills the available width keeps its size.


## Scale to fit

To keep content of varying length within a fixed space, use `ScaleToFit`.
In the example below, both frames are identical: the short name keeps its font size, while the long one is scaled down until it fits.

<<< @/snippets/scale-to-fit/example.cs{11,19}

![Two blue frames of the same size: the first with the short name 'Wireless headphones' in large text, the second with a longer product name in smaller text that fits in the frame.](/api-reference/scale-to-fit.webp){.example}

::: danger
Content with a fixed aspect ratio, such as an image or the `AspectRatio` element, can be too high at every scale. In such a case, a `DocumentLayoutException` is thrown.
To avoid it, use the `FitArea` option for images and `AspectRatioOption.Contain` for the `AspectRatio` element.
:::

::: warning
- Near the end of a page, the content is shrunk into the remaining space instead of moving to the next one. To prevent that, set `Height` or `MinHeight` before `ScaleToFit`.
- Finding the scale requires several measurements, which can reduce performance for complex content.
:::
