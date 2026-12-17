container
    .Row(row =>
    {
        row.Spacing(25);

        row.AutoItem()
            .Width(150)
            .Height(150)
            .Border(1, Colors.LightBlue.Darken3)
            .AspectRatio(2f, AspectRatioOption.Contain)
            .Background(Colors.Grey.Lighten3)
            .Text("2:1");

        row.AutoItem()
            .Width(150)
            .Height(150)
            .Border(1, Colors.LightBlue.Darken3)
            .AspectRatio(1f / 2f, AspectRatioOption.Contain)
            .Background(Colors.Grey.Lighten3)
            .Text("1:2");
    });
