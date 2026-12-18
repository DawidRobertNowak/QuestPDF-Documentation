# Inlined

The Inlined component arranges elements one after another, automatically wrapping to the next line when there is no more space.
Use it to display a collection horizontally, with consistent spacing and alignment.


## Usage

The example below adds ten blocks of different sizes.

<<< @/snippets/inlined/simple-example.cs{6-10}

![Ten light blue blocks of different sizes in two lines of five, centered horizontally, with 25-point gaps; the blocks in each line are centered vertically on a common line.](/api-reference/inlined.webp){.example}

## Spacing

| Option                | Gaps between items      |
|-----------------------|-------------------------|
| **Spacing**           | Vertical and horizontal |
| **VerticalSpacing**   | Vertical                |
| **HorizontalSpacing** | Horizontal              |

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

| Option               | Position of items                          |
|----------------------|--------------------------------------------|
| **AlignLeft**        | On the left                                |
| **AlignCenter**      | In the center                              |
| **AlignRight**       | On the right                               |
| **AlignJustify**     | Spread from edge to edge, with even gaps   |
| **AlignSpaceAround** | Spread evenly, with gaps also at both ends |

## Baseline alignment

| Option             | Items in a line are aligned by |
|--------------------|--------------------------------|
| **BaselineTop**    | Top edges                      |
| **BaselineMiddle** | Centers                        |
| **BaselineBottom** | Bottom edges                   |
