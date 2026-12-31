// step 1: generate a document that complies with PDF/A-3b
Document
    .Create(document =>
    {
        document.PDFA_Conformance(PDFA_Conformance.PDFA_3B);

        document.Page(page =>
        {
            page.Content().Text("Invoice");
        });
    })
    .GeneratePdf("invoice.pdf");

// step 2: attach the file and describe its relationship
DocumentOperation
    .Load("invoice.pdf")
    .AddAttachment(new DocumentAttachment
    {
        FilePath = "invoice.xml",
        Description = "Invoice data",
        Relationship = DocumentAttachmentRelationship.Alternative
    })
    .Save("with-attachment.pdf");
