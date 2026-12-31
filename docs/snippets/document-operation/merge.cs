DocumentOperation
    .Load("document.pdf")
    .Merge("terms.pdf")            // all pages
    .Merge("appendix.pdf", "1,3")  // only selected pages
    .Save("merged.pdf");
