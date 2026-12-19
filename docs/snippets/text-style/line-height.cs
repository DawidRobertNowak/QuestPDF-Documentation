container.Column(column =>
{
    column.Spacing(20);

    float[] lineHeights = [1f, 1.5f, 2f];

    foreach (var lineHeight in lineHeights)
    {
        column.Item()
            .Background(Colors.Grey.Lighten2)
            .Padding(5)
            .Text("A larger line height moves the lines of a " +
                  "paragraph further apart. The size of the " +
                  "letters does not change.")
            .LineHeight(lineHeight);
    }
});
