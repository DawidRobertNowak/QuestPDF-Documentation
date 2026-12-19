container.Text(text =>
{
    text.Span("The line can be ");
    text.Span("solid").Underline().DecorationSolid();
    text.Span(", ");
    text.Span("double").Underline().DecorationDouble();
    text.Span(", ");
    text.Span("wavy").Underline().DecorationWavy();
    text.Span(", ");
    text.Span("dotted").Underline().DecorationDotted();
    text.Span(" or ");
    text.Span("dashed").Underline().DecorationDashed();
    text.Span(".");
});
