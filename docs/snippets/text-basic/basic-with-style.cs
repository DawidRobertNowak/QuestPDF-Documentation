container.Column(column =>
{
    column.Spacing(10);

    column.Item()
        .Style(Cell)
        .Text("Text with blue color")
        .FontColor(Colors.LightBlue.Darken2);

    column.Item()
        .Style(Cell)
        .Text("Bold and underlined text")
        .Bold()
        .Underline();

    column.Item()
        .Style(Cell)
        .Text("Centered small text")
        .FontSize(12)
        .AlignCenter();

    static IContainer Cell(IContainer container) =>
        container.Background(Colors.Grey.Lighten2).Padding(10);
});
