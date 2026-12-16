container.MultiColumn(multiColumn =>
{
    multiColumn.Columns(3);
    multiColumn.Spacing(25);

    multiColumn
        .Content()
        .Column(column =>
        {
            column.Spacing(15);

            foreach (var sectionId in Enumerable.Range(0, 3))
            {
                foreach (var textId in Enumerable.Range(0, 2))
                    column.Item().Text(Placeholders.LoremIpsum()).Justify();

                column.Item().AspectRatio(21 / 9f).Placeholder($"Image {sectionId + 1}");
            }
        });
});
