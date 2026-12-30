DocumentOperation
    .LoadFile("document.pdf")
    .AddAttachment(new DocumentOperation.DocumentAttachment
    {
        FilePath = "invoice.xml",
        Description = "Invoice data",
        Relationship = DocumentOperation.DocumentAttachmentRelationship.Alternative
    })
    .Save("with-attachment.pdf");
