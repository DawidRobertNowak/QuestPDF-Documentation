container.Column(column =>
{
    column.Spacing(20);

    column.Item()
        .Style(Cell)
        .Text("This is an example of left-aligned text, " +
              "showcasing how the text starts from the left margin " +
              "and continues naturally across the container.")
        .AlignLeft();

    column.Item()
        .Style(Cell)
        .Text("This text is centered within its container, " +
              "creating a balanced look, especially for titles " +
              "or headers.")
        .AlignCenter();

    column.Item()
        .Style(Cell)
        .Text("This example demonstrates right-aligned text, " +
              "often used for dates or amounts of money.")
        .AlignRight();

    column.Item()
        .Style(Cell)
        .Text("Justified text adjusts the spacing between words " +
              "so that both the left and right edges of the text block " +
              "are aligned, which gives it a clean look.")
        .Justify();

    static IContainer Cell(IContainer container)
        => container.Background(Colors.Grey.Lighten2).Padding(10);
});
