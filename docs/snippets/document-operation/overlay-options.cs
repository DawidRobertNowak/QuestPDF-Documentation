DocumentOperation
    .Load("document.pdf")
    .AddOverlay(new DocumentOverlay
    {
        FilePath = "watermark.pdf",
        TargetPages = "2-z"
    })
    .Save("with-watermark.pdf");
