container.Text(text =>
{
    text.Span("Text can have an ");
    text.Span("underline").Underline();
    text.Span(", ");
    text.Span("strikethrough").Strikethrough();
    text.Span(" or ");
    text.Span("overline").Overline();
    text.Span(".");
});
