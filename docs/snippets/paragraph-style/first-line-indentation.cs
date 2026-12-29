container.Text(text =>
{
    text.ParagraphFirstLineIndentation(40);

    text.Span("Each paragraph ends with a line break. " +
              "A long one is also wrapped into several lines, " +
              "but that does not start a new paragraph.\n");

    text.Span("This is the second paragraph. " +
              "Its beginning is easy to notice, " +
              "even though the style stays the same.\n");

    text.Span("The last paragraph needs no line break.");
});
