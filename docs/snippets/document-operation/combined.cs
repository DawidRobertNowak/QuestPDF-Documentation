DocumentOperation
    .Load("document.pdf", "1-5")  // select the first five pages
    .Merge("appendix.pdf")        // append all pages of another file
    .AddOverlay("watermark.pdf")  // draw the watermark on every page
    .AddAttachment(new DocumentAttachment
    {
        FilePath = "data.csv"  // include a file inside the PDF
    })
    .Encrypt(new DocumentEncryption
    {
        AllowContentExtraction = false  // forbid copying text and graphics
    })
    .Linearize()  // optimize for viewing online
    .Save("final.pdf");
