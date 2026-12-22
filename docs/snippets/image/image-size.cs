container.Row(row =>
{
    row.Spacing(20);

    row.FlexItem().Column(column =>
    {
        column.Item().Text("Without a size");
        column.Item().Image("Resources/checkbox.png");
    });

    row.FlexItem().Column(column =>
    {
        column.Item().Text("With a set width");
        column.Item().Width(40).Image("Resources/checkbox.png");
    });
});
