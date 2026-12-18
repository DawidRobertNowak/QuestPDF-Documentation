container
    .RepeatingHeader(header => header
        .PaddingBottom(20)
        .Column(column =>
        {
            column.Item().Text("Invoice #1234")
                .FontSize(45).Bold();

            column.Item()
                .ShowOnlyFirstOccurrence()
                .PaddingTop(10)
                .Text("Issued on 5 March 2026\nDue in 14 days")
                .FontColor(Colors.LightBlue.Darken2);
        }))
    .ExtendHorizontal()
    .Column(list =>
    {
        foreach (var number in Enumerable.Range(1, 20))
        {
            list.Item()
                .Background(Colors.LightBlue.Lighten5)
                .Border(1).Padding(10)
                .Text($"Product {number}");
        }
    });
