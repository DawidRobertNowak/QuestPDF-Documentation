container
    .Background(Colors.Grey.Lighten3)
    .Padding(15)
    .RepeatingHeader(header => header
        .DefaultTextStyle(x => x.Bold())
        .Column(column =>
        {
            column.Item().ShowOnlyFirstOccurrence().Text("Customer Instructions:");
            column.Item().SkipFirstOccurrence().Text("Customer Instructions [continued]:");
        }))
    .PaddingTop(10)
    .Text("Please wrap the item in elegant gift paper and include a small blank card for a personal message. If possible, remove any price tags or invoices from the package. Make sure the wrapping is secure but easy to open without damaging the contents.");
