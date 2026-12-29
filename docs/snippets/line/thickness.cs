container.Width(200).Column(column =>
{
    column.Spacing(20);

    foreach (var thickness in new[] { 1, 2, 4, 8 })
        column.Item().LineHorizontal(thickness);
});
