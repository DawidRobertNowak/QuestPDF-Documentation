container
    .Padding(25)
    .Column(column =>
    {
        column.Spacing(10);

        column.Item().Text("Payment terms").Bold();

        column.Item()
            .PaddingHorizontal(-25)
            .LineHorizontal(2)
            .LineColor(Colors.LightBlue.Darken3);

        column.Item().Text("Due within 14 days.");
    });
