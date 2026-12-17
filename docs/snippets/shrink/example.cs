container
    .Row(row =>
    {
        row.Spacing(15);

        row.FlexItem()
            .Text("Order #1234: three items, sent by courier on the next business day.");

        row.AutoItem()
            .ShrinkVertical()
            .Background(Colors.Green.Lighten3)
            .Padding(5)
            .Text("Shipped");
    });
