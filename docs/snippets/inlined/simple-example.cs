container
    .Background(Colors.Grey.Lighten2)
    .Padding(25)
    .Border(1)
    .Background(Colors.White)
    .Inlined(inlined =>
    {
        inlined.Spacing(25);
        inlined.BaselineMiddle();
        inlined.AlignCenter();
        
        (int Width, int Height)[] blocks =
        [
            (50, 25), (25, 75), (75, 50), (25, 25), (50, 75),
            (75, 25), (25, 50), (75, 75), (50, 50), (25, 75)
        ];

        foreach (var block in blocks)
        {
            inlined.Item()
                .Width(block.Width)
                .Height(block.Height)
                .Border(1)
                .BorderColor(Colors.LightBlue.Darken3)
                .Background(Colors.LightBlue.Lighten4);
        }
    });
