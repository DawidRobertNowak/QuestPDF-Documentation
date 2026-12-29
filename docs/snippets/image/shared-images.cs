container.Column(column =>
{
    column.Spacing(15);

    string[] tasks = ["Book a hotel", "Buy tickets", "Pack a suitcase"];
    var checkbox = Image.FromFile("Resources/checkbox.png");

    foreach (var task in tasks)
    {
        column.Item().Row(row =>
        {
            row.Spacing(8);
            row.AutoItem().Width(28).Image(checkbox);
            row.FlexItem().AlignMiddle().Text(task);
        });
    }
});
