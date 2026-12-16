container.Column(column =>
{
    column.Spacing(10);
    
    foreach (var i in Enumerable.Range(1, 7))
    {
        column.Item().Row(row =>
        {
            row.FixedItem(26).Image("Resources/bulletpoint.png");
            row.FixedItem(5);
            row.FlexItem().Text($"Item {i}");
        });
    }
});
