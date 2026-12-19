container.Text(text =>
{
    text.DefaultTextStyle(x => x
        .Light()
        .LetterSpacing(-0.1f)
        .WordSpacing(0.1f));

    text.Span("Changing typography settings helps create ");

    text.Span("significant")
        .Black()
        .LetterSpacing(0.2f)
        .BackgroundColor(Colors.Grey.Lighten2);

    text.Span(" visual contrast.");
});
