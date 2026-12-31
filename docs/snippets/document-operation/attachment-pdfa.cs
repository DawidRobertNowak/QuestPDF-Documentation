DocumentOperation
    .Load("document.pdf")
    .AddAttachment(new DocumentAttachment
    {
        FilePath = "invoice.xml",
        Description = "Invoice data",
        Relationship = DocumentAttachmentRelationship.Alternative
    })
    .Save("with-attachment.pdf");
