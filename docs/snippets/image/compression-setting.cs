container.Column(column =>
{
    column.Spacing(10);

    column.Item()
        .Image("Resources/Photos/photo.jpg")
        .WithCompressionQuality(ImageCompressionQuality.VeryLow);

    column.Item()
        .Image("Resources/Photos/photo.jpg")
        .WithCompressionQuality(ImageCompressionQuality.VeryHigh);
});
