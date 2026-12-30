---
outline: false
---

# Debug pointer

The `DebugPointer` element gives a name to a part of the document, which helps you find the source of a layout error.
The name is visible in the document hierarchy in the QuestPDF Companion App, as well as in the message of the `DocumentLayoutException`.
It does not appear in the final PDF output.

<!--@include: tip-debugging.md-->


## Detailed errors

By default, the exception contains only a general description of the problem. To see where it occurred, enable the detailed message during development:

<<< @/snippets/debug-pointer/settings.cs


## Example

Place `DebugPointer` before the content you want to name. In the example below, the image is higher than the page, so the document cannot be generated:

<<< @/snippets/debug-pointer/example.cs{4,8}

The exception shows the path to the problem, with the name at the end, and then the reason:

```text{8,12-14}
The layout issue is likely present in the following part of the document:

-> Document
-> Page
-> Page
-> Content
...
-> Product image

🚨 Constrained 🚨
==================
Available Space: (Width: 495.000, Height: 742.000)
Wrap Reason: The available vertical space is less than the minimum height.
Configuration: H=2000.0
```

The 🚨 icon marks the element that most likely causes the problem. The message above is shortened: the original also describes the elements inside and explains the other icons.
