page.Content().Column(column =>
{
    column.Item().Compose(TitlePage);
    column.Item().PageBreak();
    column.Item().Compose(c => Section(c, "Red", Colors.Red.Lighten3, 6));
    column.Item().PageBreak();
    column.Item().Compose(c => Section(c, "Green", Colors.Green.Lighten3, 12));
    column.Item().PageBreak();
    column.Item().Compose(c => Section(c, "Blue", Colors.Blue.Lighten3, 6));
    column.Item().PageBreak();
    column.Item().Compose(c => Section(c, "Yellow", Colors.Yellow.Lighten3, 3));
});
