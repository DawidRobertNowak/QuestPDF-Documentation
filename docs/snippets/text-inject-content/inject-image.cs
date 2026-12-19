container.Text(text =>
{
    text.Span("A unit test can either ");

    text.Element()
        .PaddingBottom(-5)
        .Height(24)
        .Image("Resources/unit-test-completed-icon.png");

    text.Span(" pass").FontColor(Colors.Green.Medium);
    text.Span(" or ");

    text.Element()
        .PaddingBottom(-5)
        .Height(24)
        .Image("Resources/unit-test-failed-icon.png");

    text.Span(" fail").FontColor(Colors.Red.Medium);
    text.Span(".");
});
