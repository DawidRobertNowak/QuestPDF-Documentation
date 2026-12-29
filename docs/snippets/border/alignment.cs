container.Row(row =>
{
    row.Spacing(40);

    var color = Colors.LightBlue.Medium.WithOpacity(0.4f);

    row.FlexItem()
        .Border(16, color)
        .BorderAlignmentInside()
        .Background(Colors.Grey.Medium)
        .Padding(25)
        .Text("Inside");

    row.FlexItem()
        .Border(16, color)
        .BorderAlignmentMiddle()
        .Background(Colors.Grey.Medium)
        .Padding(25)
        .Text("Middle");

    row.FlexItem()
        .Border(16, color)
        .BorderAlignmentOutside()
        .Background(Colors.Grey.Medium)
        .Padding(25)
        .Text("Outside");
});
