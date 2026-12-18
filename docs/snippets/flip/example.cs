container
    .Column(column =>
    {
        column.Spacing(10);

        column.Item()
            .Background(Colors.Grey.Lighten2)
            .Padding(10)
            .Text("Sample text");

        column.Item()
            .Background(Colors.Grey.Lighten2)
            .FlipHorizontal()
            .Padding(10)
            .Text("Sample text");

        column.Item()
            .Background(Colors.Grey.Lighten2)
            .FlipVertical()
            .Padding(10)
            .Text("Sample text");

        column.Item()
            .Background(Colors.Grey.Lighten2)
            .FlipOver()
            .Padding(10)
            .Text("Sample text");
    });
