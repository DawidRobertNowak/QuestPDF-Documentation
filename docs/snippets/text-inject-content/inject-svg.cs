container.Text(text =>
{
    text.Span("To sync your email inbox, please click the ");

    text.Element()
        .PaddingBottom(-5)
        .Height(24)
        .Svg("Resources/mail-synchronize-icon.svg");

    text.Span(" icon.");
});
