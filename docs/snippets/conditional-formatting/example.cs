container.Table(table =>
{
    table.Columns(columns =>
    {
        columns.Flex();
        columns.Fixed(120);
        columns.Fixed(120);
    });

    table.Header(header =>
    {
        header.Cell().Style(HeaderCell).Text("Product");
        header.Cell().Style(HeaderCell).AlignRight().Text("Month");
        header.Cell().Style(HeaderCell).AlignRight().Text("Year");
    });

    foreach (var product in products)
    {
        table.Cell().Style(Cell).Text(product.Name);
        ChangeCell(product.MonthChange);
        ChangeCell(product.YearChange);
    }

    void ChangeCell(int change)
    {
        table.Cell()
            .Style(cell => Highlight(cell, change))
            .Style(Cell)
            .AlignRight()
            .Text($"{change:+0;-0;0}%");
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
