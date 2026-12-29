container.Column(column =>
{
    string[] chapters = ["Introduction", "Research", "Summary"];

    column.Spacing(10);

    foreach (var chapter in chapters)
    {
        column.Item().SectionLink(chapter).Row(row =>
        {
            row.Spacing(5);

            row.AutoItem().MaxWidth(350).Text(chapter);

            row.FlexItem()
                .AlignBottom()
                .PaddingBottom(5)
                .LineHorizontal(1.5f)
                .LineDashPattern([1.5f, 4.5f]);

            row.AutoItem().AlignBottom().Text(text =>
            {
                text.BeginPageNumberOfSection(chapter);
            });
        });
    }

    foreach (var chapter in chapters)
    {
        column.Item().PageBreak();
        column.Item().Section(chapter).Text(chapter).FontSize(32);
    }
});
