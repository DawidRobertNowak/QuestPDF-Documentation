document.Page(page =>
{
    page.ContinuousSize(400);
    page.Margin(25);
    page.DefaultTextStyle(x => x.FontSize(24));

    page.Header().Text("Large");

    page.Content()
        .DefaultTextStyle(x => x.FontColor(Colors.Blue.Darken2))
        .Column(column =>
        {
            column.Item().Text("Large, blue");

            column.Item().Text(text =>
            {
                text.DefaultTextStyle(x => x.Bold());

                text.Span("Large, blue, bold, ");
                text.Span("underlined").Underline();
            });
        });
});
