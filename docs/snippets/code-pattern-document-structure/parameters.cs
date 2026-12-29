container.Row(row =>
{
    row.FlexItem().Compose(c =>
        Address(c, "From", "12 Long Street", "Kraków"));

    row.FlexItem().Compose(c =>
        Address(c, "To", "5 Garden Square", "London"));

    void Address(
        IContainer container, string title, string street, string city)
    {
        container.Column(column =>
        {
            column.Item().Text(title).Bold();
            column.Item().Text(street);
            column.Item().Text(city);
        });
    }
});
