public class SectionComponent : IComponent
{
    private readonly List<(string Label, IContainer Content)> fields = [];

    public void Text(string label, string text)
    {
        Custom(label).Text(text);
    }

    public IContainer Custom(string label)
    {
        var content = EmptyContainer.Create();
        fields.Add((label, content));
        return content;
    }

    public void Compose(IContainer container)
    {
        container.Column(column =>
        {
            foreach (var field in fields)
            {
                column.Item().Row(row =>
                {
                    row.FixedItem(120)
                        .Border(1, Colors.Grey.Medium)
                        .Background(Colors.Grey.Lighten3)
                        .Padding(10)
                        .Text(field.Label);

                    row.FlexItem()
                        .Border(1, Colors.Grey.Medium)
                        .Padding(10)
                        .Element(field.Content);
                });
            }
        });
    }
}
