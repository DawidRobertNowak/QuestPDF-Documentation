# Inlined

The Inlined component arranges elements sequentially in a line, automatically wrapping to the next line when needed. 
This layout is particularly useful when you need to display a collection of elements horizontally with consistent spacing and alignment options.


## Usage

The example below adds ten blocks of different sizes.

<<< @/snippets/inlined/simple-example.cs{6-10}

![Ten light blue blocks of different sizes in two lines of five, centered horizontally, with 25-point gaps; the blocks in each line are centered vertically on a common line.](/api-reference/inlined.webp){.example}

## Spacing

| Option                | Description                                          |
|-----------------------|------------------------------------------------------|
| **Spacing**           | Sets the vertical and horizontal gaps between items. |
| **VerticalSpacing**   | Sets the vertical gaps between items.                |
| **HorizontalSpacing** | Sets the horizontal gaps between items.              |

<<< @/snippets/inlined/spacing-example.cs{8-9}

![The same ten blocks in two lines of five, aligned to the left and to the top, with 30-point gaps between blocks and a 15-point gap between the lines.](/api-reference/inlined-spacing.webp){.example}

::: info Obsolete API in 2026.12
| Obsolete                                       | Use instead                         |
|------------------------------------------------|-------------------------------------|
| `inlined.Spacing(5, Unit.Millimetre)`           | `inlined.Spacing(5.Mm())`           |
| `inlined.VerticalSpacing(5, Unit.Millimetre)`   | `inlined.VerticalSpacing(5.Mm())`   |
| `inlined.HorizontalSpacing(5, Unit.Millimetre)` | `inlined.HorizontalSpacing(5.Mm())` |
:::

## Horizontal alignment

| Option               | Description                                                                               |
|----------------------|-------------------------------------------------------------------------------------------|
| **AlignLeft**        | Aligns items horizontally to the left side.                                               |
| **AlignCenter**      | Aligns items horizontally to the center.                                                  |
| **AlignRight**       | Aligns items horizontally to the right side.                                              |
| **AlignJustify**     | Distributes items horizontally, ensuring even spacing from edge to edge of the container. |
| **AlignSpaceAround** | Spaces items equally in a horizontal arrangement, both between items and at the ends.     |

## Baseline alignment

| Option             | Description                                                                     |
|--------------------|---------------------------------------------------------------------------------|
| **BaselineTop**    | Positions items vertically such that their top edges align on a single line.    |
| **BaselineMiddle** | Positions items to have their centers in a straight horizontal line.            |
| **BaselineBottom** | Positions items vertically such that their bottom edges align on a single line. |
