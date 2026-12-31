DocumentOperation
    .Load("protected.pdf", password: "password")
    .AddOverlay("watermark.pdf")
    .Save("result.pdf");
