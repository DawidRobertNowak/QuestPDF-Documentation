---
outline: false
---


# Rotate

Rotates content, either by 90 degrees together with its layout, or only visually by any angle.

| Method                           | Rotation                                                                          |
|----------------------------------|-----------------------------------------------------------------------------------|
| **RotateLayoutClockwise**        | 90 degrees clockwise                                                              |
| **RotateLayoutCounterclockwise** | 90 degrees counterclockwise                                                       |
| **Rotate**                       | Any angle, clockwise around the center; a negative value rotates counterclockwise |


## Rotate by 90 degrees {#constrained}

Width and height are swapped, so the rotated content takes exactly the space it needs.

::: warning
Methods placed later in the chain also change direction: horizontal becomes vertical, and vice versa.
:::

In the example below, the rotated label leaves more space for the definition.

<<< @/snippets/rotate/rotate-layout-example.cs{6}

<div class="example-pair">
<div>

#### Without rotation

![A wide blue label 'Definition' on the left and a grey box with a definition of a variable in four lines on the right.](/api-reference/rotate-layout-without.webp){.example}

</div>
<div>

#### With rotation

![A narrow blue label with the text 'Definition' running from bottom to top, and a wider grey box with the same definition in three lines.](/api-reference/rotate-layout.webp){.example}

</div>
</div>


## Rotate by any angle {#free}

The space taken in the layout stays the same, so the rotated content can extend beyond it and overlap other elements.
In the example below, the blue border marks that space.

<<< @/snippets/rotate/rotate-angle-example.cs{4}

![A blue frame and a grey box with the text 'Rotated content', rotated slightly clockwise; the corners of the box extend beyond the frame.](/api-reference/rotate-angle.webp){.example}


::: info Obsolete API in 2026.8
| Obsolete                  | Use instead                                |
|---------------------------|--------------------------------------------|
| `container.RotateLeft()`  | `container.RotateLayoutCounterclockwise()` |
| `container.RotateRight()` | `container.RotateLayoutClockwise()`        |
:::
