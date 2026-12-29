container
    .Width(400)
    .Height(300)
    .BackgroundLayer(layer => layer.SkiaSharpRasterizedCanvas((canvas, size) =>
    {
        using var photo = SKBitmap.Decode("Resources/landscape.jpg");

        // Clamp prevents semi-transparent edges
        using var blur = SKImageFilter.CreateBlur(5, 5, SKShaderTileMode.Clamp);
        using var paint = new SKPaint { ImageFilter = blur };

        var area = new SKRect(0, 0, size.Width, size.Height);
        canvas.DrawBitmap(photo, area, paint);
    }))
    .AlignCenter()
    .AlignMiddle()
    .Text("Travel report")
    .FontColor(Colors.White)
    .FontSize(36)
    .Bold();
