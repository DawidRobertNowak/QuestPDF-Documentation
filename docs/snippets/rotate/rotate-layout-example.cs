container
    .Row(row =>
    {
        row.AutoItem()
            .Background(Colors.LightBlue.Darken3)
            .RotateLayoutCounterclockwise()
            .Padding(5)
            .AlignCenter()
            .Text("Definition")
            .FontColor(Colors.White);

        row.FlexItem()
            .Background(Colors.Grey.Lighten2)
            .Padding(15)
            .Text("A variable is a named storage location in memory that holds a value.");
    });
