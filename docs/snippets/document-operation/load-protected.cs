DocumentOperation
    .Load("protected.pdf", password: "password")
    // changes to the document
    .Save("result.pdf");
