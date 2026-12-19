container.Column(column =>
{
    column.Spacing(20);

    column.Item()
        .Background(Colors.Grey.Lighten2)
        .Padding(10)
        .Text(Placeholders.LoremIpsum());

    column.Item()
        .Background(Colors.Grey.Lighten2)
        .Padding(10)
        .Text(Placeholders.LoremIpsum())
        .ClampLines(3);
});
