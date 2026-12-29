container
    .BackgroundLayer(layer => layer.Svg(size =>
    {
        return FormattableString.Invariant($"""
            <svg viewBox="0 0 {size.Width} {size.Height}">
                <path
                    d="M 0 0
                       H {size.Width}
                       V {size.Height - 30}
                       L 0 {size.Height}
                       Z"
                    fill="{Colors.LightBlue.Darken2}" />
            </svg>
            """);
    }))
    .Padding(20)
    .PaddingBottom(30)
    .Text("Annual report")
    .FontColor(Colors.White)
    .FontSize(28)
    .Bold();
