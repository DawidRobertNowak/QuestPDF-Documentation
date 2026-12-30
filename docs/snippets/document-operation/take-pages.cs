DocumentOperation
    .LoadFile("document.pdf")
    .TakePages("1,3,5-10")
    .Save("selected.pdf");
