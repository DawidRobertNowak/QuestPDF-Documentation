byte[] document = File.ReadAllBytes("document.pdf");

byte[] result = DocumentOperation
    .Load(document)
    .AddOverlay("watermark.pdf")
    .Save();
