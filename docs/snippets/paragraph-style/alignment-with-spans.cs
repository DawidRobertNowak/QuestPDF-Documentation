container.Text(text =>
{
    text.AlignCenter();

    text.Span("Centering applies to both spans, ");
    text.Span("bold only to this one.").Bold();
});
