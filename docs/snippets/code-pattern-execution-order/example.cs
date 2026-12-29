container.Column(column =>
{
    column.Spacing(25);

    column.Item()
        .Border(1)
        .Background(Colors.LightBlue.Lighten4)
        .Padding(15)
        .Text("background → padding");

    column.Item()
        .Border(1)
        .Padding(15)
        .Background(Colors.LightBlue.Lighten4)
        .Text("padding → background");
});
