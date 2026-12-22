container
    .Border(1, Colors.Grey.Medium)
    .CornerRadius(15)
    .Table(table =>
    {
        table.Columns(columns =>
        {
            columns.Flex();
            columns.Fixed(120);
        });

        table.Header(header =>
        {
            header.Cell().Style(HeaderCell).Text("Product").Bold();
            header.Cell().Style(HeaderCell).Text("Price").Bold();
        });

        table.Cell().Style(Cell).Text("Notebook");
        table.Cell().Style(Cell).Text("$4.50");

        table.Cell().Style(Cell).Text("Fountain pen");
        table.Cell().Style(Cell).Text("$28.00");

        table.Cell().Style(Cell).Text("Desk lamp");
        table.Cell().Style(Cell).Text("$39.90");

        IContainer HeaderCell(IContainer container)
        {
            return Cell(container.Background(Colors.Grey.Lighten3));
        }

        IContainer Cell(IContainer container)
        {
            return container.Border(1, Colors.Grey.Medium).Padding(12);
        }
    });
