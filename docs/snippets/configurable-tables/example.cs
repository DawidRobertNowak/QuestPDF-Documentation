container.Table(table =>
{
    table.Columns(columns =>
    {
        foreach (var column in reportColumns)
        {
            if (column.Width is float width)
                columns.Fixed(width);
            else
                columns.Flex();
        }
    });

    table.Header(header =>
    {
        foreach (var column in reportColumns)
            header.Cell().Style(HeaderCell).Text(column.Header);
    });

    foreach (var product in products)
    {
        foreach (var column in reportColumns)
        {
            table.Cell()
                .Style(Cell)
                .Text(product.GetValueOrDefault(column.Property));
        }
    }

    IContainer HeaderCell(IContainer container) => container
        .Background(Colors.LightBlue.Lighten4)
        .Padding(8)
        .DefaultTextStyle(x => x.Bold());

    IContainer Cell(IContainer container) => container
        .BorderBottom(1)
        .BorderColor(Colors.Grey.Lighten2)
        .Padding(8);
});
