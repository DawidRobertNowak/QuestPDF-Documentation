container.Row(row =>
{
    row.Spacing(50);

    foreach (var offset in new[] { -8, 0, 8 })
    {
        row.FlexItem()
            .Shadow(new BoxShadowStyle
            {
                Color = Colors.Grey.Darken1,
                Blur = 8,
                OffsetX = offset,
                OffsetY = offset
            })
            .Background(Colors.White)
            .Padding(15)
            .Text($"Offset: {offset}");
    }
});
