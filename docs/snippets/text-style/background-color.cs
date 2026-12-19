container.Text(text =>
{
    text.Span("The term ");

    text.Span("algorithm")
        .BackgroundColor(Colors.Yellow.Lighten3);

    text.Span(" refers to a set of steps that solve a problem.");
});
