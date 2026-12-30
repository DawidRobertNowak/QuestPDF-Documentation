DocumentOperation
    .LoadFile("document.pdf")
    .TakePages("1-5")
    .MergeFile("appendix.pdf", "1,3")
    .Save("merged.pdf");
