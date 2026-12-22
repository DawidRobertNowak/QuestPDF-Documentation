container.Column(column =>
{
    column.Spacing(10);

    column.Item()
        .Background("#B3E5FC")
        .Padding(10)
        .Text("HEX code");

    column.Item()
        .Background(Colors.LightBlue.Lighten4)
        .Padding(10)
        .Text("Predefined palette");

    column.Item()
        .Background(Color.FromRGB(179, 229, 252))
        .Padding(10)
        .Text("RGB values");
});
