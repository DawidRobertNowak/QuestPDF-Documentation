container.Column(column =>
{
    column.Spacing(25);

    column.Item()
        .Text("Click the logo to open the NuGet website.");

    column.Item()
        .Width(150)
        .Hyperlink("https://www.nuget.org")
        .Svg("Resources/nuget-logo.svg");
});
