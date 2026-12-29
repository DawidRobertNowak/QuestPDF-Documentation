---
outline: false
---

# Charts

QuestPDF can display charts created by any library that exports SVG. They stay sharp at any zoom level.

The examples below use [ScottPlot](https://scottplot.net/), a free library with an MIT license. Install it separately:

```bash
dotnet add package ScottPlot
```

The `Svg` method accepts a function that receives the available size and returns the chart. Set the height, for example with `AspectRatio`. Otherwise, the chart takes the rest of the page.


## Pie chart

<<< @/snippets/chart/pie-chart-example.cs{8,28}

![A ring chart with five labeled slices in shades of blue and grey: Certificates, Contracts, Reports, Labels and Invoices.](/api-reference/chart-pie.webp){.example}


## Bar chart

<<< @/snippets/chart/bar-example.cs{10,35}

![A chart with eight blue bars, one per month from January to August; the number of generated documents grows from 120 to 285.](/api-reference/chart-bars.webp){.example}

For other chart types, see the [ScottPlot Cookbook](https://scottplot.net/cookbook/5.0/).


## Fonts

ScottPlot does not see fonts registered in QuestPDF. To use your own font, register it in both libraries before creating the first chart:

```csharp
// at application startup
FontManager.RegisterFontFromFile("Fonts/JetBrainsMono-Regular.ttf");

ScottPlot.Fonts.AddFontFile("JetBrains Mono", "Fonts/JetBrainsMono-Regular.ttf");
ScottPlot.Fonts.Default = "JetBrains Mono";
```

::: warning
If ScottPlot cannot find a font, it uses another one without an error. On a server with no fonts installed, labels can even disappear, so register the font there too.
:::
