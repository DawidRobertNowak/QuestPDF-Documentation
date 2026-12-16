container.MultiColumn(multiColumn =>
{
    multiColumn.Spacing(30);
    multiColumn.BalanceHeight();

    multiColumn
        .Content()
        .Column(column =>
        {
            column.Spacing(15);
            
            foreach (var textId in Enumerable.Range(0, 5))
                column.Item().Text(Placeholders.LoremIpsum()).Justify();
        });
});
