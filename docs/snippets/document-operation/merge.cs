DocumentOperation
    .Load("document.pdf")
    .Merge("terms.pdf")
    .Merge("appendix.pdf")
    .Save("merged.pdf");
