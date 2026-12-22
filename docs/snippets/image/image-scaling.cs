container.Inlined(inlined =>
{
    inlined.Spacing(20);

    inlined.Item().Width(265).Column(column =>
    {
        column.Item().Text("FitWidth");
        column.Item()
            .Height(200)
            .Border(2, Colors.LightBlue.Darken3)
            .Image("Resources/Photos/photo.jpg")
            .FitWidth();
    });

    inlined.Item().Width(265).Column(column =>
    {
        column.Item().Text("FitHeight");
        column.Item()
            .Height(140)
            .Border(2, Colors.LightBlue.Darken3)
            .Image("Resources/Photos/photo.jpg")
            .FitHeight();
    });

    inlined.Item().Width(265).Column(column =>
    {
        column.Item().Text("Contain");
        column.Item()
            .Height(200)
            .Border(2, Colors.LightBlue.Darken3)
            .Image("Resources/Photos/photo.jpg")
            .Contain();
    });

    inlined.Item().Width(265).Column(column =>
    {
        column.Item().Text("Contain");
        column.Item()
            .Height(140)
            .Border(2, Colors.LightBlue.Darken3)
            .Image("Resources/Photos/photo.jpg")
            .Contain();
    });

    inlined.Item().Width(265).Column(column =>
    {
        column.Item().Text("Cover");
        column.Item()
            .Height(90)
            .Border(2, Colors.LightBlue.Darken3)
            .Image("Resources/Photos/photo.jpg")
            .Cover();
    });

    inlined.Item().Width(265).Column(column =>
    {
        column.Item().Text("Stretch");
        column.Item()
            .Height(90)
            .Border(2, Colors.LightBlue.Darken3)
            .Image("Resources/Photos/photo.jpg")
            .Stretch();
    });
});
