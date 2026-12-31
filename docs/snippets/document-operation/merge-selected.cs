DocumentOperation
    .Load("document.pdf", "1-5")
    .Merge("appendix.pdf", "1,3")
    .Save("merged.pdf");
