container
    .Column(column =>
    {
        column.Spacing(15);
        
        column.Item()
            .Style(Label)
            .Text("Short text");
        
        column.Item()
            .Style(Label)
            .Text("A longer text");
        
        column.Item()
            .Style(Label)
            .Text("The longest text in the column");
        
        static IContainer Label(IContainer container) => container
            .ShrinkHorizontal()
            .Background(Colors.Grey.Lighten3)
            .CornerRadius(15)
            .Padding(15);
    });
