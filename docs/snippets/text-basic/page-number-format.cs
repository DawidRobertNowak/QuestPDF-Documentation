container.Text(text =>
{
    text.Span("Page ");
    text.CurrentPageNumber().Format(number => $"{number:D3}");
});
