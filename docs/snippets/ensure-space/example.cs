container
    .Column(column =>
    {
        column.Spacing(20);

        column.Item().Text("Chapter 1").FontSize(60).Bold();
        column.Item().Text(Placeholders.LoremIpsum());

        column.Item()
            .EnsureSpace(200)
            .Background(Colors.LightBlue.Lighten5)
            .Column(list =>
            {
                foreach (var number in Enumerable.Range(1, 10))
                {
                    list.Item()
                        .Border(1).Padding(10)
                        .Text($"Product {number}");
                }
            });
    });
