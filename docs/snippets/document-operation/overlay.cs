DocumentOperation
    .LoadFile("document.pdf")
    .OverlayFile(new DocumentOperation.LayerConfiguration
    {
        FilePath = "watermark.pdf",
        RepeatSourcePages = "1"
    })
    .Save("with-watermark.pdf");
