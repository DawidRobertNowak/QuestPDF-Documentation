container
    .DefaultTextStyle(x => x.FontFamily("JetBrains Mono"))
    .Column(column =>
    {
        column.Spacing(10);

        column.Item().Text("Regular from the font file");
        column.Item().Text("Simulated bold").Bold();
        column.Item().Text("Simulated italic").Italic();
    });
