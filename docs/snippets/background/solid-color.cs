container.Column(column =>
{
    column.Spacing(20);

    column.Item()
        .Background(Colors.LightBlue.Lighten4)
        .Padding(15)
        .Text("Background, then padding");

    column.Item()
        .Padding(15)
        .Background(Colors.LightBlue.Lighten4)
        .Text("Padding, then background");
});
