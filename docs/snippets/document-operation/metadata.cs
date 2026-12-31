// step 1: generate a document that complies with PDF/A-3b
Document
    .Create(document =>
    {
        document.PDFA_Conformance(PDFA_Conformance.PDFA_3B);

        document.Page(page =>
        {
            page.Content().Text("Your invoice content");
        });
    })
    .GeneratePdf("invoice.pdf");

// step 2: extend its metadata
var metadata = @"
    <rdf:Description rdf:about='' xmlns:custom='http://example.com/custom'>
        <custom:Value>Example metadata</custom:Value>
    </rdf:Description>";

DocumentOperation
    .Load("invoice.pdf")
    .ExtendMetadata(metadata)
    .Save("with-metadata.pdf");
