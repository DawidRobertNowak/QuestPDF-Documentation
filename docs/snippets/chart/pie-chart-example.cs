container.Column(column =>
{
    column.Item()
        .Text("Generated documents\nby type [%]")
        .AlignCenter()
        .Bold();

    column.Item().AspectRatio(1).Svg(size =>
    {
        using var plot = new ScottPlot.Plot();

        var pie = plot.Add.Pie([
            CreateSlice("Certificates", 8, Colors.Grey.Lighten1),
            CreateSlice("Contracts", 12, Colors.LightBlue.Lighten2),
            CreateSlice("Reports", 30, Colors.LightBlue.Darken2),
            CreateSlice("Labels", 12, Colors.Grey.Darken1),
            CreateSlice("Invoices", 38, Colors.Indigo.Darken4)
        ]);

        pie.DonutFraction = 0.5;
        pie.SliceLabelDistance = 1.5;
        pie.LineColor = ScottPlot.Colors.White;
        pie.LineWidth = 3;

        plot.Axes.Frameless();
        plot.HideGrid();

        return plot.GetSvgXml((int)size.Width, (int)size.Height);
    });

    ScottPlot.PieSlice CreateSlice(string label, int value, Color color)
    {
        return new ScottPlot.PieSlice
        {
            Label = label,
            LabelStyle = { FontSize = 16 },
            Value = value,
            FillColor = new ScottPlot.Color(color.Hex)
        };
    }
});
