page.Background().Dynamic(new ChangeBarsComponent());

page.Content().Text(text =>
{
    text.Span("Each bar in the margin marks a line with a ");
    AddChange("corrected");
    text.Span(" word. The code does not know in advance where the text ");
    text.Span("will be divided into lines, so the position of every ");
    AddChange("highlighted");
    text.Span(" word has to be captured.");

    void AddChange(string word)
    {
        text.Span(word).BackgroundColor(Colors.LightBlue.Lighten4);

        // an invisible marker right after the word
        text.Element().Height(15).CaptureContentPosition("change");
    }
});
