---
outline: false
---


# Length units

All sizes and distances in QuestPDF are given in points, following the PDF specification: 72 points equal 1 inch.
A plain number always means points and needs no conversion.

| Length         | In points |
|----------------|-----------|
| 1 inch         | 72        |
| 1 centimetre   | ≈ 28.35   |
| 1 millimetre   | ≈ 2.83    |

## Converting to points

To give a length in millimetres, centimetres or inches, convert it to points with the `Mm`, `Cm` or `Inch` method:

```csharp
using QuestPDF.Fluent;

.Padding(20)          // points
.Padding(5.Mm())      // millimetres
.Padding(2.Cm())      // centimetres
.Padding(0.5.Inch())  // inches
```

## Length class

The same conversions are available in the `Length` class, which is part of the `QuestPDF.Infrastructure` namespace.
`Length.Cm(2)` gives the same result as `2.Cm()`:

```csharp
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

.Padding(Length.Cm(2))
```


::: info Obsolete API in 2026.12
The `Unit` enum and all overloads that accept it are obsolete. Existing code keeps working and produces the same documents.

| Obsolete                                   | Use instead                       |
|--------------------------------------------|-----------------------------------|
| `container.Padding(20, Unit.Point)`        | `container.Padding(20)`           |
| `container.Padding(5, Unit.Millimetre)`    | `container.Padding(5.Mm())`       |
| `container.Padding(2, Unit.Centimetre)`    | `container.Padding(2.Cm())`       |
| `container.Padding(0.05f, Unit.Meter)`     | `container.Padding(5.Cm())`       |
| `container.Padding(1, Unit.Inch)`          | `container.Padding(1.Inch())`     |
| `container.Padding(0.25f, Unit.Feet)`      | `container.Padding(3.Inch())`     |
| `container.Padding(500, Unit.Mil)`         | `container.Padding(0.5.Inch())`   |
:::
