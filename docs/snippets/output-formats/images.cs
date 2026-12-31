// save to files: image0.png, image1.png, ...
document.GenerateImages(imageIndex => $"image{imageIndex}.png");

// return as byte arrays
IEnumerable<byte[]> images = document.GenerateImages();
