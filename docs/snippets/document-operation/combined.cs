DocumentOperation
    .LoadFile("document.pdf")
    .TakePages("1-5")
    .MergeFile("appendix.pdf")
    .OverlayFile(new DocumentOperation.LayerConfiguration
    {
        FilePath = "watermark.pdf",
        RepeatSourcePages = "1"
    })
    .AddAttachment(new DocumentOperation.DocumentAttachment
    {
        FilePath = "data.csv"
    })
    .Encrypt(new DocumentOperation.Encryption256Bit
    {
        OwnerPassword = "owner-password",
        AllowContentExtraction = false
    })
    .Linearize()
    .Save("final.pdf");
