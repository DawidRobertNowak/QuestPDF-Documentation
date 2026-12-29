container.Column(column =>
{
    column.Spacing(10);

    column.Item()
        .Text("Documents generated per month")
        .AlignCenter()
        .Bold();

    column.Item().AspectRatio(2).Svg(size =>
    {
        double[] positions = [1, 2, 3, 4, 5, 6, 7, 8];
        double[] values = [120, 150, 135, 180, 210, 195, 240, 285];

        string[] labels =
        [
            "Jan", "Feb", "Mar", "Apr",
            "May", "Jun", "Jul", "Aug"
        ];

        using var plot = new ScottPlot.Plot();

        foreach (var bar in plot.Add.Bars(positions, values).Bars)
        {
            bar.FillColor = new ScottPlot.Color(Colors.LightBlue.Darken2.Hex);
            bar.LineWidth = 0;
        }

        plot.Axes.Bottom.SetTicks(positions, labels);
        plot.Axes.Bottom.TickLabelStyle.FontSize = 16;
        plot.Axes.Left.TickLabelStyle.FontSize = 16;
        plot.Axes.Margins(bottom: 0);
        plot.Grid.XAxisStyle.IsVisible = false;

        return plot.GetSvgXml((int)size.Width, (int)size.Height);
    });
});
