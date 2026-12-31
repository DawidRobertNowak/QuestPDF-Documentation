// on top of the content
DocumentOperation
    .Load("document.pdf")
    .AddOverlay("watermark.pdf")
    .Save("with-overlay.pdf");

// beneath the content
DocumentOperation
    .Load("document.pdf")
    .AddUnderlay("watermark.pdf")
    .Save("with-underlay.pdf");
