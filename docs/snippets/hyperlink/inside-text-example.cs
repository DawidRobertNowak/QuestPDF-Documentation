container.Text(text =>
{
    text.Span("To learn more, visit the ");

    text.Hyperlink("QuestPDF website", "https://www.questpdf.com")
        .FontColor(Colors.LightBlue.Darken2)
        .Underline();

    text.Span(".");
});
