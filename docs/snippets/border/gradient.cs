container.Row(row =>
{
    row.Spacing(20);

    Color[] colors = [Colors.LightBlue.Lighten4, Colors.Indigo.Darken4];

    foreach (var angle in new[] { 0, 45, 90 })
        row.FlexItem()
            .Border(10)
            .BorderLinearGradient(angle, colors)
            .AspectRatio(1)
            .Padding(20)
            .Text($"{angle}°");
});
