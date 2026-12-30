DocumentOperation
    .LoadFile("document.pdf")
    .AddAttachment(new DocumentOperation.DocumentAttachment
    {
        FilePath = "data.csv",
        Description = "Supporting data table"
    })
    .Save("with-attachment.pdf");
