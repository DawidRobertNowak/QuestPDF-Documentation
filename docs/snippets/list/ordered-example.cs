container.Column(column =>
{
    column.Spacing(10);
    
    string[] items =
    [
        "Each list item is a row with two parts.",
        "The first part is a fixed-width item that holds the number.",
        "The second part is a flexible item that takes the remaining width and holds the text.",
        "When the text is too long to fit on one line, it wraps onto the next line and stays aligned with the first one.",
        "The numbers stay aligned too, because every row uses the same width for the first part."
    ];
    
    for (var i = 0; i < items.Length; i++)
    {
        column.Item().Row(row =>
        {
            row.FixedItem(35).Text($"{i + 1}.");
            row.FlexItem().Text(items[i]);
        });
    }
});
