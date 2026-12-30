container.Column(column =>
{
    column.Spacing(15);

    foreach (var block in blocks)
        column.Item().Compose(c => Block(c, block));
});
