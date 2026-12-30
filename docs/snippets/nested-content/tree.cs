void Tree(IContainer container, Category category)
{
    container.Column(column =>
    {
        column.Spacing(8);
        column.Item().Text(category.Name);

        foreach (var child in category.Children)
            column.Item().PaddingLeft(25).Compose(c => Tree(c, child));
    });
}
