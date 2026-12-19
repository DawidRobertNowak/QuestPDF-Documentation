container.Column(column =>
{
    column.Spacing(20);

    column.Item()
        .Text("Default spacing between words");

    column.Item()
        .Text("Wider spacing between words")
        .WordSpacing(0.5f);

    column.Item()
        .Text("Tighter spacing between words")
        .WordSpacing(-0.1f);
});
