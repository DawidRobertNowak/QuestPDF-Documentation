container.Column(column =>
{
    column.Spacing(10);

    column.Item().Text(text =>
    {
        text.Span("The national flag of Poland").Bold();
        text.Span(" has two horizontal stripes of equal height: white and red.");
    });

    column.Item()
        .AspectRatio(8 / 5f)
        .Image(DrawFlag);

    // uses the SkiaSharp library to draw the image
    byte[] DrawFlag(ImageSize size)
    {
        using var bitmap = new SKBitmap(size.Width, size.Height);
        using var canvas = new SKCanvas(bitmap);
        using var red = new SKPaint { Color = SKColor.Parse("#BB0A30") };

        canvas.Clear(SKColors.White);
        canvas.DrawRect(0, size.Height / 2f, size.Width, size.Height / 2f, red);

        return bitmap.Encode(SKEncodedImageFormat.Png, 100).ToArray();
    }
});
