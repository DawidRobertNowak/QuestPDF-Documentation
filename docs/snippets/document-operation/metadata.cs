// step 1: generate a document that complies with PDF/A-3b
Document
    .Create(document =>
    {
        document.Page(page =>
        {
            page.Content().Text("Your invoice content");
        });
    })
    .WithSettings(new DocumentSettings
    {
        PDFA_Conformance = PDFA_Conformance.PDFA_3B
    })
    .GeneratePdf("invoice.pdf");

// step 2: extend its metadata
var metadata = @"
    <custom:Metadata xmlns:custom='http://example.com/custom'>
        <custom:Value>Example metadata</custom:Value>
    </custom:Metadata>";

DocumentOperation
    .LoadFile("invoice.pdf")
    .ExtendMetadata(metadata)
    .Save("with-metadata.pdf");
