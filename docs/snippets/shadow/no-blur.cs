container
    .Shadow(new BoxShadowStyle
    {
        Color = Colors.LightBlue.Lighten3,
        Blur = 0,
        OffsetX = 8,
        OffsetY = 8
    })
    .Background(Colors.White)
    .Border(1, Colors.LightBlue.Darken3)
    .Padding(15)
    .Text("Sharp shadow");
