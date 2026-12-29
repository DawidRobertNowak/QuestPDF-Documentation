container.Column(column =>
{
    string[] chapters = ["Introduction", "Research", "Summary"];

    column.Item().Text("Contents").FontSize(60);

    foreach (var chapter in chapters)
    {
        column.Item().Row(row =>
        {
            row.FlexItem().Text(chapter);

            row.AutoItem().Text(text =>
            {
                text.BeginPageNumberOfSection(chapter);
            });
        });
    }

    foreach (var chapter in chapters)
    {
        column.Item().PageBreak();

        column.Item().Section(chapter).Text(text =>
        {
            text.Span(chapter + "\n").FontSize(60);
            text.Span(Placeholders.LoremIpsum());
        });
    }
});
