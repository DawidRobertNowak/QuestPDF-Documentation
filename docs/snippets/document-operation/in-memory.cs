byte[] document = File.ReadAllBytes("document.pdf");

byte[] result = DocumentOperation
    .Load(document)
    .Merge("appendix.pdf")
    .Save();
