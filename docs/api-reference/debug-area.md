---
outline: false
---

# Debug area

The `DebugArea` element helps you visually debug document layouts by drawing a labeled box around its content.
This aids in understanding spacing, alignment and pinpointing specific sections of the document during development.

<!--@include: tip-debugging.md-->


<div id="api"></div>

## Example

Place `DebugArea` in any part of the chain to see how much space is available there. In the example below, the distance between the two boxes is the padding:

<<< @/snippets/debug-area/example.cs{2,4}

![A large red box labeled 'Before padding', with a smaller blue box labeled 'After padding' inside.](/api-reference/debug-area.webp){.example}

Both the label and the color are optional. The default color is red. See [Colors](/concepts/colors.md) for other options.

::: warning
The box is also visible in the generated PDF, so remove it when the document is ready.
:::
