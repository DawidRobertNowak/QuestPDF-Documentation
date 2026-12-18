container
    .Column(column =>
    {
        column.Spacing(20);

        foreach (var chapter in Enumerable.Range(1, 3))
        {
            column.Item()
                .KeepTogether()
                .Background(Colors.LightBlue.Lighten5)
                .Padding(15)
                .Column(inner =>
                {
                    inner.Item()
                        .Text($"Chapter {chapter}")
                        .FontSize(50).Bold();
                    inner.Item().Text(Placeholders.LoremIpsum());
                });
        }
    });
