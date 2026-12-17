container
    .Column(column =>
    {
        column.Spacing(15);

        column.Item()
            .Text("Inspection report")
            .FontSize(28)
            .Bold();

        column.Item()
            .ExtendVertical()
            .Border(1, Colors.LightBlue.Darken3)
            .Padding(10)
            .Text("Notes:");
    });
