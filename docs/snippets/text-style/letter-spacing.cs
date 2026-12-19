container.Column(column =>
{
    column.Spacing(20);

    column.Item()
        .Text("Default spacing between letters");

    column.Item()
        .Text("Wider spacing between letters")
        .LetterSpacing(0.2f);

    column.Item()
        .Text("Tighter spacing between letters")
        .LetterSpacing(-0.05f);
});
