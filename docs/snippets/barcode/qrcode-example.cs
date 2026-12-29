container
    .Background(Colors.Grey.Lighten3)
    .Padding(25)
    .Row(row =>
    {
        const string url = "https://www.questpdf.com";

        row.Spacing(20);

        row.FlexItem().AlignMiddle().Text(text =>
        {
            text.Span("Scan the code to open the QuestPDF website or ");
            text.Hyperlink("use this link", url)
                .Underline()
                .FontColor(Colors.LightBlue.Darken2);
            text.Span(".");
        });

        row.FixedItem(140)
            .AspectRatio(1)
            .Background(Colors.White)
            .Svg(size =>
            {
                var writer = new ZXing.BarcodeWriterSvg
                {
                    Format = ZXing.BarcodeFormat.QR_CODE,
                    Options = new ZXing.Common.EncodingOptions
                    {
                        Width = (int)size.Width,
                        Height = (int)size.Height
                    }
                };

                return writer.Write(url).Content;
            });
    });
