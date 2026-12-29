container.Column(column =>
{
    column.Spacing(25);

    column.Item()
        .Background(Colors.LightBlue.Lighten4)
        .Padding(15)
        .AlignCenter()
        .Border(1)
        .Text("The border is centered\nwith the text");

    column.Item()
        .Background(Colors.LightBlue.Lighten4)
        .Padding(15)
        .Border(1)
        .Text("Only the lines of text\nare centered")
        .AlignCenter();
});
