container
    .Background(Colors.Grey.Lighten2)
    .Padding(20)
    .Column(column =>
    {
        column.Item()
            .Unconstrained()
            .OffsetX(-40)
            .OffsetY(-40)
            .Background(Colors.LightBlue.Darken3)
            .Padding(5)
            .Text("NEW")
            .FontColor(Colors.White);

        column.Item().Text("QuestPDF 2026.12");
        column.Item().Text("Release notes");
    });
