container
    .Column(column =>
    {
        var products = new[]
        {
            (Name: "Laptop", IsOnSale: true),
            (Name: "Keyboard", IsOnSale: false),
            (Name: "Monitor", IsOnSale: true),
            (Name: "Headphones", IsOnSale: false)
        };

        foreach (var product in products)
        {
            column.Item().Border(1).Padding(10).Row(row =>
            {
                row.FlexItem().Text(product.Name);

                row.AutoItem()
                    .ShowIf(product.IsOnSale)
                    .Text("On sale")
                    .FontColor(Colors.LightBlue.Darken2);
            });
        }
    });
