container
    .Height(250)
    .Border(1, Colors.LightBlue.Darken3)
    .Padding(25)
    .Row(row =>
    {
        row.Spacing(15);

        row.FlexItem()
            .AlignTop()
            .MinHeight(100)
            .Background(Colors.Grey.Lighten2)
            .Text("Short text");

        row.FlexItem()
            .AlignTop()
            .MinHeight(100)
            .Background(Colors.Grey.Lighten2)
            .Text("This long text needs more than 100 points of height");

        row.FlexItem()
            .AlignTop()
            .MaxHeight(100)
            .Background(Colors.Grey.Lighten2)
            .Text("Short text");

        row.FlexItem()
            // no AlignTop()
            .MaxHeight(100)
            .Background(Colors.Grey.Lighten2)
            .Text("Stretched by the row");
    });
