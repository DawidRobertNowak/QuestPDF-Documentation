container.MultiColumn(multiColumn =>
{
    multiColumn.Columns(2);
    multiColumn.Spacing(50);

    multiColumn
        .Spacer()
        .AlignCenter()
        .LineVertical(2)
        .LineColor(Colors.Grey.Medium);
    
    multiColumn
        .Content()
        .Column(column =>
        {
            column.Spacing(15);

            foreach (var textId in Enumerable.Range(0, 4))
                column.Item().Text(Placeholders.LoremIpsum()).Justify();
        });
});
