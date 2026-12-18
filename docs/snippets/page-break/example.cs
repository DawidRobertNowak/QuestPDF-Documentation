container
    .Column(column =>
    {
        column.Spacing(20);

        column.Item().Text("Chapter 1").FontSize(60).Bold();
        column.Item().Text(Placeholders.LoremIpsum());

        column.Item()
            .Text("Page break used here")
            .FontSize(45).FontColor(Colors.LightBlue.Darken2);
        column.Item().PageBreak();

        column.Item().Text("Chapter 2").FontSize(60).Bold();
        column.Item().Text(Placeholders.LoremIpsum());
    });
