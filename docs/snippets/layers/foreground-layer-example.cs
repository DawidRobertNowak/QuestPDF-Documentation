container
    .ForegroundLayer(layer => layer
        .AlignCenter()
        .AlignMiddle()
        .Text("DRAFT")
        .FontSize(96).ExtraBold().FontColor(Colors.Red.Medium.WithAlpha(64)))
    .Column(column =>
    {
        column.Spacing(15);
        
        column.Item().Text("Meeting notes").Bold();
        column.Item().Text("The team reviewed the first version of the quarterly report and agreed on the remaining tasks.");
        column.Item().Text("The final version will be shared after all comments are addressed.");
    });
