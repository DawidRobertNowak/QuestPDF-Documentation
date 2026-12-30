container.Table(table =>
{
    table.Columns(columns =>
    {
        columns.Fixed(120);
        columns.Flex();
    });

    table.Cell().LabelCell("Product");
    table.Cell().ValueCell().Text("Desk lamp");

    table.Cell().LabelCell("Price");
    table.Cell().ValueCell().Text("$39.90");

    table.Cell().LabelCell("Color");
    table.Cell().ValueCell().Background(Colors.LightBlue.Darken2);
});
