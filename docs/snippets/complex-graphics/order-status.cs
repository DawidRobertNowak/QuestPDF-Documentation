container.Row(row =>
{
    AddStep("Ordered", Colors.LightBlue.Darken2);
    AddStep("Shipped", Colors.LightBlue.Darken2);
    AddStep("Delivered", Colors.Grey.Darken1);

    void AddStep(string label, Color color)
    {
        row.FlexItem()
            .BackgroundLayer(layer =>
                layer.Svg(size => CreateArrow(size, color)))
            .PaddingVertical(10)
            .AlignCenter()
            .Text(label)
            .FontColor(Colors.White)
            .FontSize(16);
    }

    string CreateArrow(Size size, Color color)
    {
        const int tip = 15;

        return FormattableString.Invariant($"""
            <svg viewBox="0 0 {size.Width} {size.Height}">
                <path
                    d="M 0 0
                       H {size.Width - tip}
                       L {size.Width} {size.Height / 2}
                       L {size.Width - tip} {size.Height}
                       H 0
                       L {tip} {size.Height / 2}
                       Z"
                    fill="{color}" />
            </svg>
            """);
    }
});
