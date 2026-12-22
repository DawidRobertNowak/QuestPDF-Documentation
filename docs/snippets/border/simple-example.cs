container
    .Border(2, Colors.LightBlue.Darken3)
    .Background(Colors.LightBlue.Lighten5)
    .Padding(15)
    .Text(text =>
    {
        text.Span("TIP: ").Bold();
        text.Span("You can use borders to visually separate elements. ");
        text.Span("They work with text, images and containers.");
    });
