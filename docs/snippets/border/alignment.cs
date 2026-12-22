container.Row(row =>
{
    row.Spacing(40);

    var color = Colors.LightBlue.Darken3.WithAlpha(0.5f);

    row.FlexItem()
        .Border(16, color)
        .BorderAlignmentInside()
        .Background(Colors.Grey.Lighten2)
        .Padding(25)
        .Text("Inside");

    row.FlexItem()
        .Border(16, color)
        .BorderAlignmentMiddle()
        .Background(Colors.Grey.Lighten2)
        .Padding(25)
        .Text("Middle");

    row.FlexItem()
        .Border(16, color)
        .BorderAlignmentOutside()
        .Background(Colors.Grey.Lighten2)
        .Padding(25)
        .Text("Outside");
});
