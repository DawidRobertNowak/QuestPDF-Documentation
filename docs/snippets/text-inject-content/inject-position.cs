container.Column(column =>
{
    column.Spacing(10);

    var values = Enum.GetValues<TextInjectedElementAlignment>();

    foreach (var alignment in values)
    {
        column.Item().Text(text =>
        {
            text.Span("Typography ");

            text.Element(alignment)
                .Width(8).Height(8)
                .Background(Colors.LightBlue.Medium);

            text.Span($" {alignment}");
        });
    }
});
