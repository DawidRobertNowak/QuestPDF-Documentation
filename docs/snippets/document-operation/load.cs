DocumentOperation
    .Load("document.pdf")
    .AddOverlay("watermark.pdf")
    .Save("result.pdf");
