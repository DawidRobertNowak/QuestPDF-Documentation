container.Row(row =>
{
    row.Spacing(15);

    row.AutoItem().Text("Text on the left");
    row.AutoItem().LineVertical(3);
    row.AutoItem().Text("Text on the right");
});
