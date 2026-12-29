container
    .Background(Colors.Grey.Lighten3)
    .Padding(25)
    .Row(row =>
    {
        const string productId = "1234567";

        row.Spacing(20);

        row.FlexItem().AlignMiddle().Text(text =>
        {
            text.Span("Product: ").Bold();
            text.Span("notebook, A5 format\n");

            text.Span("Product ID: ").Bold();
            text.Span(productId);
        });

        row.AutoItem()
            .Background(Colors.White)
            .PaddingVertical(10)
            .Width(200)
            .Height(75)
            .Svg(size =>
            {
                var writer = new ZXing.BarcodeWriterSvg
                {
                    Format = ZXing.BarcodeFormat.EAN_8,
                    Options = new ZXing.Common.EncodingOptions
                    {
                        Width = (int)size.Width,
                        Height = (int)size.Height
                    }
                };

                return writer.Write(productId).Content;
            });
    });
