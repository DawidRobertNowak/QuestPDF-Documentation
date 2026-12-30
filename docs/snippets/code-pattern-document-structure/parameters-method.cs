private void Section(
    IContainer container, string name, Color color, int boxes)
{
    container.Column(column =>
    {
        column.Spacing(15);

        column.Item()
            .Background(color)
            .Padding(10)
            .Text($"{name} section")
            .FontSize(24)
            .Bold();

        column.Item().Text(Placeholders.LoremIpsum());

        column.Item().Inlined(inlined =>
        {
            inlined.Spacing(15);

            for (var i = 0; i < boxes; i++)
            {
                inlined.Item()
                    .Width(106)
                    .Height(75)
                    .Background(color);
            }
        });
    });
}
