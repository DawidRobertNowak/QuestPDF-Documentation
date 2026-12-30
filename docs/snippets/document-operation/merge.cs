DocumentOperation
    .LoadFile("document.pdf")
    .MergeFile("terms.pdf")
    .MergeFile("appendix.pdf")
    .Save("merged.pdf");
