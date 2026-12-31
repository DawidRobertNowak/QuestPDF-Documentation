DocumentOperation
    .Load("document.pdf")
    .AddAttachment(new DocumentAttachment
    {
        FilePath = "data.csv",
        Description = "Source data of the report"
    })
    .Save("with-attachment.pdf");
