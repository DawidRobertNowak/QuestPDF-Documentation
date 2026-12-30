DocumentOperation
    .LoadFile("protected.pdf", "password")
    .TakePages("1-3")
    .Save("selected.pdf");
