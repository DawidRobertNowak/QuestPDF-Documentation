container
    .Row(row =>
    {
        row.Spacing(25);

        row.FlexItem()
            .AspectRatio(1f)
            .Background(Colors.Grey.Lighten2)
            .Text("1:1");

        row.FlexItem()
            .AspectRatio(4f / 3f)
            .Background(Colors.Grey.Lighten2)
            .Text("4:3");

        row.FlexItem()
            .AspectRatio(16f / 9f)
            .Background(Colors.Grey.Lighten2)
            .Text("16:9");
    });
