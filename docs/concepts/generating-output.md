# Output formats

The primary goal of the QuestPDF library is to generate PDF files.
However, it also supports other output formats such as SVG and images.

The examples on this page use the following document:

<<< @/snippets/output-formats/document.cs


## Generating PDF files

The `GeneratePdf` method saves the document to a file, or returns its content for further use:

<<< @/snippets/output-formats/pdf.cs{2,5,9}

An existing file is replaced only when the generation succeeds.

During development, use `GeneratePdfAndShow` to open the result in the default application.

To return a PDF from a web endpoint, see [Integration with ASP.NET](/examples/aspnet-integration.md).


## Generating SVG files

The `GenerateSvg` method returns the content of a separate SVG file for each page:

<<< @/snippets/output-formats/svg.cs{1}

::: warning
SVG files may look different from the PDF:

- They contain only the names of fonts. When a font is not installed on the device, the text is displayed with another one.
- Shadows have sharp edges, without the blur effect.
- Links to sections of the document do not work, unlike those to websites.
:::


## Generating images

The `GenerateImages` method creates a separate image for each page:

<<< @/snippets/output-formats/images.cs{2,5}

Links do not work in images, and their text cannot be selected.


### Image settings

To change the format, quality or resolution, provide the settings:

<<< @/snippets/output-formats/image-settings.cs{3-5}

| Property                     | Description                                                                                                                   | Default |
|------------------------------|-------------------------------------------------------------------------------------------------------------------------------|---------|
| **ImageFormat**              | `Png`, `Jpeg` or `Webp`.                                                                                                      | `Png`   |
| **ImageCompressionQuality**  | From `VeryLow` to `Best`. A lower value makes the file smaller, but less accurate. Does not affect `Png`, which is lossless. | `High`  |
| **RasterDpi**                | Number of pixels per inch. A higher value gives sharper images and larger files. By default, an A4 page has 2380 × 3368 pixels. | `288`   |
| **UseTransparentBackground** | Replaces the white background with a transparent one. Does not affect `Jpeg`, which has no transparency.                      | `false` |

These settings apply to entire pages saved as images. To control the quality of pictures placed inside a PDF, see [Image optimization](/api-reference/image/optimization.md).


## Layout errors

Sometimes an element cannot fit on any page, for example because it is too wide. In such a case, a `DocumentLayoutException` is thrown.

By default, its message does not say which element is the cause. To see the most likely one, with its location and size, enable detailed errors:

<<< @/snippets/debug-pointer/settings.cs

The search for this element starts only after a failure, so it does not slow down successful generation. To name the elements in the message, see [Debug pointer](/api-reference/debug-pointer.md).

::: warning
The detailed message may include data from the document's content, such as fragments of its text.
This helps with diagnosis, but may also expose private information, so take care when logging or forwarding these exceptions.
:::

<!--@include: ../api-reference/tip-debugging.md-->
