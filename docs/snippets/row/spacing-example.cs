container
    .Width(220)
    .Height(50)
    .Row(row =>
    {
        row.Spacing(10);

        row.FlexItem(2).Background(Colors.Grey.Medium);
        row.FlexItem(3).Background(Colors.Grey.Lighten1);
        row.FlexItem(5).Background(Colors.Grey.Lighten2);
    });
