# Shadow

Draws a shadow behind the box. Add `Background`, otherwise it shows through under the content.

<<< @/snippets/shadow/simple.cs{2}

![The text 'Important content' in a white box with a soft grey shadow on the right and at the bottom.](/api-reference/shadow-simple.webp){.example}

The shadow takes no extra space, so leave some room around the box.

<div id="color"></div>

| Property    | Description                                             | Default              |
|-------------|---------------------------------------------------------|----------------------|
| **Color**   | Solid or [semi-transparent](/concepts/colors.md#alpha-channel) | `Colors.Grey.Medium` |
| **Blur**    | Softness of the edges                                   | 0                    |
| **Spread**  | Extra size on all sides, negative makes it smaller      | 0                    |
| **OffsetX** | Shift to the right, negative to the left                | 0                    |
| **OffsetY** | Shift down, negative up                                 | 0                    |

<!--@include: tip-unit.md-->


## Blur

The higher the value, the softer and wider the shadow.

<<< @/snippets/shadow/blur.cs{11}

![Three white boxes labelled 'Blur: 4', 'Blur: 10' and 'Blur: 25', each with a softer and wider shadow.](/api-reference/shadow-blur.webp){.example}

::: tip
Blurred shadows slow down generation and enlarge the file, so avoid them in long documents. A [sharp shadow](#sharp-shadow) has almost no cost.
:::


## Spread

Makes the shadow larger than the box without softening its edges.

<<< @/snippets/shadow/spread.cs{12}

![Three white boxes labelled 'Spread: 0', 'Spread: 5' and 'Spread: 10', each with a wider dark band around it.](/api-reference/shadow-spread.webp){.example}


<div id="offset-x"></div>
<div id="offset-y"></div>

## Offset

Moves the shadow away from the center of the box.

<<< @/snippets/shadow/offset.cs{12-13}

![Three white boxes labelled 'Offset: -8', 'Offset: 0' and 'Offset: 8': the shadow is moved up and to the left, centered, and moved down and to the right.](/api-reference/shadow-offset.webp){.example}


<div id="without-blur-fast"></div>

## Sharp shadow

Without blur, the shadow is a plain shape, so it needs an offset or a spread to be visible.

<<< @/snippets/shadow/no-blur.cs{5}

![The text 'Sharp shadow' in a white box with a thin blue border and a light blue shadow with hard edges, moved down and to the right.](/api-reference/shadow-no-blur.webp){.example}


## Rounded corners

::: tip
Place `CornerRadius` right next to `Shadow`, in any order. See [Rounded corners](/api-reference/rounded-corners.md) for examples.
:::
