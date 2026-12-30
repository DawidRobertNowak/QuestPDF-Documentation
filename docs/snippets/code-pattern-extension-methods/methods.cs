public static class TableExtensions
{
    public static void LabelCell(this IContainer container, string text)
    {
        container
            .CellStyle(Colors.Grey.Lighten3)
            .Text(text)
            .Bold();
    }

    public static IContainer ValueCell(this IContainer container)
    {
        return container.CellStyle(Colors.White);
    }

    private static IContainer CellStyle(this IContainer container, Color color)
    {
        return container
            .Border(1)
            .Background(color)
            .Padding(10);
    }
}
