---
outline: false
---

# Shared Images

A repeated image, such as an icon or a logo, can be loaded once and shared. Without sharing, QuestPDF scales and compresses it again for each use, and the PDF file contains many copies.

Create an `Image` object and pass it wherever the image is needed:

<<< @/snippets/image/shared-images.cs{6,13}

![A list of three travel tasks, each with the same checkbox icon on the left.](/api-reference/image-shared.webp){.example}

For a photo repeated 20 times, sharing reduces the PDF size from 418 KB to 22 KB and makes generation about 20 times faster.


## Sharing between documents

The same object can be used in many documents, also when they are generated at the same time. Load it once and keep it for the lifetime of the application:

```csharp{3,7}
public static class Assets
{
    public static readonly Image Logo = Image.FromFile("logo.png");
}

// in any document
container.Image(Assets.Logo);
```


## Automatic sharing

Files up to 1 MB provided as a path are shared automatically, so they do not need an `Image` object. Larger files, byte arrays and streams are loaded again for each use.

::: warning
An automatically shared file is kept in memory until the application is closed. When it changes on the disk, documents still show the old version. To always use the current one, provide the content instead of the path: `container.Image(File.ReadAllBytes("chart.png"))`.
:::
