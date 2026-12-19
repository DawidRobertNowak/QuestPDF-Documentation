container.Text(text =>
{
    text.ParagraphFirstLineIndentation(40);

    text.Line("Each paragraph ends with a line break. " +
              "A long one is also wrapped into several lines, " +
              "but that does not start a new paragraph.");

    text.Line("This is the second paragraph. " +
              "Its beginning is easy to notice, " +
              "even though the style stays the same.");

    text.Span("The last paragraph needs no line break.");
});
