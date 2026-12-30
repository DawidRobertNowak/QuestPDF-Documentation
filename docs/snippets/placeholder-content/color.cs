container.Column(column =>
{
    column.Spacing(10);

    foreach (var i in Enumerable.Range(0, 5))
    {
        column.Item()
            .Text(Placeholders.Label())
            .FontColor(Placeholders.Color());
    }
});
