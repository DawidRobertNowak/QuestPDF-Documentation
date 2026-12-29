container.Row(row =>
{
    row.Spacing(10);

    row.FlexItem()
        .Image("Resources/Photos/photo.jpg")
        .WithRasterDpi(36);

    row.FlexItem()
        .Image("Resources/Photos/photo.jpg")
        .WithRasterDpi(288);
});
