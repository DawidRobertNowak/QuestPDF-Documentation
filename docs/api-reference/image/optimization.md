---
outline: false
---

# Optimization

Before an image is placed in a PDF file, QuestPDF scales it down to the size it takes on the page and compresses the result. The default settings suit most documents. Change them when the file is too large or the images are not sharp enough.


## Image compression

Compression reduces the file size at the cost of visual quality. The default level is `High`.

<<< @/snippets/image/compression-setting.cs{7,11}

Each photo has a close-up on its right.

![The same mountain landscape twice, each time with a close-up of the sky and a peak. The top close-up is blocky and has distorted colors, while the bottom one is smooth.](/api-reference/image-compression.webp){.example}

The last column shows how much space the photo from this example takes. The original file has 1266 KB.

| ImageCompressionQuality | JPEG quality (out of 100) | Size in the PDF |
|-------------------------|---------------------------|-----------------|
| **Best**                | 100                       | 925 KB          |
| **VeryHigh**            | 90                        | 282 KB          |
| **High**                | 75                        | 127 KB          |
| **Medium**              | 50                        | 80 KB           |
| **Low**                 | 25                        | 47 KB           |
| **VeryLow**             | 10                        | 22 KB           |

::: warning
This setting does not change images with an alpha channel (transparency), because they are saved as PNG. To make them smaller, lower the DPI.
:::


## Image DPI

DPI (dots per inch) describes the density of pixels on the page. A higher value gives a sharper image and a larger file.

For example, an image that takes 3×4 inches on the page is scaled down to 900×1200 pixels at 300 DPI. A smaller original is never enlarged.

The default is 288. When the value is too low, the image becomes blurry:

<<< @/snippets/image/dpi-setting.cs{7,11}

![The same mountain landscape twice. The left photo is blurry with visible pixels, while the right one is sharp.](/api-reference/image-dpi.webp){.example}


## Global settings

Both values can be set for the entire document. Settings of a single image take priority.

```csharp{9-13}
Document
    .Create(document =>
    {
        document.Page(page =>
        {
            page.Content().Image("photo.jpg");
        });
    })
    .WithSettings(new DocumentSettings
    {
        ImageCompressionQuality = ImageCompressionQuality.Medium,
        ImageRasterDpi = 144
    })
    .GeneratePdf("document.pdf");
```

`ImageRasterDpi` also controls the quality of other elements that PDF cannot store as vector graphics, such as blurred shadows.


## Using original image

The `UseOriginalImage` method skips both scaling and compression. Use it for images that are already optimized or have to keep their full quality.

```csharp{3}
container
    .Image("photo.jpg")
    .UseOriginalImage();
```

::: info
The [GenerateImages](/concepts/generating-output.md) method always uses original images, so the settings from this page do not affect its results.
:::
