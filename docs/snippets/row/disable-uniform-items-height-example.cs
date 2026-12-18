container
    .Row(row =>
    {
        row.Spacing(15);
        
        row.FlexItem()
            .Style(Label)
            .Text("This item has a longer text. It wraps onto more lines than the text next to it, so this item is the tallest one in the row.");
        
        row.FlexItem()
            .Style(Label)
            .Text("This item has a shorter text.");
        
        static IContainer Label(IContainer container) => container
            .ShrinkVertical()
            .Background(Colors.Grey.Lighten2)
            .CornerRadius(15)
            .Padding(15);
    });
