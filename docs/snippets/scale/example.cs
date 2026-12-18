container
    .Column(column =>
    {
        column.Spacing(10);

        column.Item()
            .AlignLeft()
            .Background(Colors.Grey.Lighten2)
            .Padding(10)
            .Text("Sample text");

        column.Item()
            .AlignLeft()
            .Background(Colors.Grey.Lighten2)
            .Scale(1.5f)
            .Padding(10)
            .Text("Sample text");

        column.Item()
            .AlignLeft()
            .Background(Colors.Grey.Lighten2)
            .ScaleHorizontal(1.5f)
            .Padding(10)
            .Text("Sample text");

        column.Item()
            .AlignLeft()
            .Background(Colors.Grey.Lighten2)
            .ScaleVertical(1.5f)
            .Padding(10)
            .Text("Sample text");
    });
