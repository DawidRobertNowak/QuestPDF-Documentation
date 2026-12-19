container.Column(column =>
{
    column.Spacing(10);

    column.Item()
        .Text("Without ligatures: fly and fight")
        .FontSize(28);

    column.Item()
        .Text("With ligatures: fly and fight")
        .FontSize(28)
        .EnableFontFeature(FontFeatures.StandardLigatures);
});
