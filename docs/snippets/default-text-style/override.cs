container
    .DefaultTextStyle(x => x.Bold().Underline())
    .Column(column =>
    {
        column.Spacing(10);

        column.Item()
            .Text("Inherited bold and underline");

        column.Item()
            .Text("Inherited bold, no underline")
            .Underline(false);

        column.Item()
            .Text("Inherited underline, normal weight")
            .NormalWeight();
    });
