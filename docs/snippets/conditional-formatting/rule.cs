IContainer Highlight(IContainer container, int change)
{
    if (change > 5)
        return container
            .Background(Colors.Green.Lighten4)
            .DefaultTextStyle(x => x.FontColor(Colors.Green.Darken3).Bold());

    if (change < -5)
        return container
            .Background(Colors.Red.Lighten4)
            .DefaultTextStyle(x => x.FontColor(Colors.Red.Darken3).Bold());

    return container;
}
