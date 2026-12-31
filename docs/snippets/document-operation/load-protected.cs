DocumentOperation
    .Load("protected.pdf", password: "password")
    .Merge("appendix.pdf")
    .Save("result.pdf");
