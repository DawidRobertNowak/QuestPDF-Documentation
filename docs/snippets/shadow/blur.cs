container.Row(row =>
{
    row.Spacing(50);

    foreach (var blur in new[] { 4, 10, 25 })
    {
        row.FlexItem()
            .Shadow(new BoxShadowStyle
            {
                Color = Colors.Grey.Darken1,
                Blur = blur
            })
            .Background(Colors.White)
            .Padding(15)
            .Text($"Blur: {blur}");
    }
});
