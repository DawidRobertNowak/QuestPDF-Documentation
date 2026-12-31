// generate the document without saving it on the disk
byte[] input = Document
    .Create(document =>
    {
        document.Page(page =>
        {
            page.Content().Text("Created in memory");
        });
    })
    .GeneratePdf();

byte[] output = DocumentOperation
    .Load(input)
    // changes to the document
    .Save();
