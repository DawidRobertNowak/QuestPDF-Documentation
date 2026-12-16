container
    .Height(50)
    .Row(row =>
    {
        row.FlexItem().Background(Colors.Grey.Darken1);
        row.FixedItem(10);
        row.FlexItem().Background(Colors.Grey.Medium);
        row.FixedItem(20);
        row.FlexItem().Background(Colors.Grey.Lighten1);
        row.FixedItem(30);
        row.FlexItem().Background(Colors.Grey.Lighten2);
    });
