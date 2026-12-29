container.Column(column =>
{
    column.Spacing(10);

    column.Item().Text("Text above the line");
    column.Item().LineHorizontal(2);
    column.Item().Text("Text below the line");
});
