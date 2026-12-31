var settings = new ImageGenerationSettings
{
    ImageFormat = ImageFormat.Jpeg,
    ImageCompressionQuality = ImageCompressionQuality.Medium,
    RasterDpi = 144
};

document.GenerateImages(imageIndex => $"image{imageIndex}.jpg", settings);
