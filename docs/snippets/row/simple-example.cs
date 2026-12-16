container
    .Width(325)
    .Row(row =>
    {
        row.FixedItem(100)
            .Background(Colors.Grey.Medium)
            .Padding(10)
            .Text("100pt");

        row.FlexItem()
            .Background(Colors.Grey.Lighten1)
            .Padding(10)
            .Text("75pt");

        row.FlexItem(2)
            .Background(Colors.Grey.Lighten2)
            .Padding(10)
            .Text("150pt");
    });
