container.Column(column =>
{
    column.Spacing(10);

    // twice as wide as high
    column.Item().Image(Placeholders.Image(200, 100));

    // fills the available space
    column.Item().Height(150).Image(Placeholders.Image);
});
