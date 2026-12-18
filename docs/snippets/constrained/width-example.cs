container
    .Width(400)
    .Border(1, Colors.LightBlue.Darken3)
    .Padding(25)
    .Column(column =>
    {
        column.Spacing(15);

        column.Item()
            .AlignLeft()
            .MinWidth(200)
            .Background(Colors.Grey.Lighten2)
            .Text("Short text");

        column.Item()
            .AlignLeft()
            .MinWidth(200)
            .Background(Colors.Grey.Lighten2)
            .Text("This text is wider than 200 points");

        column.Item()
            .AlignLeft()
            .MaxWidth(200)
            .Background(Colors.Grey.Lighten2)
            .Text("Short text");

        column.Item()
            .MaxWidth(200)
            .Background(Colors.Grey.Lighten2)
            .Text("This text is wider than 200 points");
    });
