container
    .PaddingVertical(15)
    .Border(2)
    .Row(row =>
    {
        row.FlexItem()
            .Background(Colors.Grey.Lighten3)
            .Compose(c => PricingItem(c, "Community", "Free"));
        
        row.FlexItem()
            .ZIndex(1)
            .Padding(-15)
            .Border(1)
            .Background(Colors.Grey.Lighten1)
            .PaddingTop(15)
            .Compose(c => PricingItem(c, "Professional", "$1999"));
        
        row.FlexItem()
            .Background(Colors.Grey.Lighten3)
            .Compose(c => PricingItem(c, "Enterprise", "$4999")); 

        void PricingItem(IContainer container, string name, string formattedPrice)
        {
            container
                .Padding(25)
                .Column(column =>
                {
                    column.Item().AlignCenter().Text(name).FontSize(24).Black();
                    column.Item().AlignCenter().Text(formattedPrice).FontSize(20).SemiBold();
                    
                    column.Item().PaddingHorizontal(-25).PaddingVertical(10).LineHorizontal(1);
                    
                    foreach (var i in Enumerable.Range(1, 4))
                    {
                        column.Item()
                            .PaddingTop(10)
                            .AlignCenter()
                            .Text($"Feature {i}")
                            .FontSize(16)
                            .Light();
                    }
                });
        }
    });
