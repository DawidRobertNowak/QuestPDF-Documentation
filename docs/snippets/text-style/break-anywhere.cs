container.Column(column =>
{
    column.Spacing(20);

    var text = "Related transactions: 8f14e45fceea167a, " +
               "5a36dedd4bea2543 and 9b2c7e1f0d4a6c8e.";

    column.Item()
        .Background(Colors.Grey.Lighten2)
        .Text(text);

    column.Item()
        .Background(Colors.Grey.Lighten2)
        .Text(text)
        .BreakAnywhere();
});
