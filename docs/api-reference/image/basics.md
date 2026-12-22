---
outline: false
---

# Image

Places an image in the document. It can come from a file, a byte array or a stream.

<div id="usage"></div>

```csharp
// a file
container.Image("logo.png");

// a byte array, such as an image from a database
byte[] imageData = File.ReadAllBytes("logo.png");
container.Image(imageData);

// a stream
using var stream = File.OpenRead("logo.png");
container.Image(stream);
```

Supported formats: JPEG, PNG, BMP and WEBP. For vector graphics, see [SVG](/api-reference/image/svg.md).

::: details How to fix **FileNotFoundException**
A relative path works only when the file is copied to the folder with the built application. To do so, add this to your `.csproj` file:

```xml
<ItemGroup>
    <None Update="assets/logo.png" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

You can also target an entire folder:

```xml
<ItemGroup>
    <None Update="assets/**" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

The same setting is also available via the GUI in your preferred IDE.
:::


<div id="limiting-image-size"></div>

## Image size

By default, an image fills the available width, even a small icon. Set the [width or height](/api-reference/width.md), and the other side adjusts. With both, the whole image fits inside the given area.

<<< @/snippets/image/image-size.cs{14}

![The same checkbox icon twice: without a size it is large and fills its half of the page, with a set width it is small.](/api-reference/image-size.webp){.example}

::: tip
The number of pixels does not determine the size in the document, only the sharpness. The more an image is enlarged, the blurrier it gets.
:::


## Image scaling

These methods decide what happens when the image and its area have different proportions:

| Method        | Description                                      |
|---------------|--------------------------------------------------|
| **FitWidth**  | Fills the width, the height adjusts              |
| **FitHeight** | Fills the height, the width adjusts              |
| **Contain**   | Shows everything, some space may stay empty      |
| **Cover**     | Fills the area, cuts off what extends beyond it  |
| **Stretch**   | Fills the area, distorts the image               |

`Cover` and `Stretch` need an area with a set width and height, otherwise the image may not appear.

<<< @/snippets/image/image-scaling.cs{12,22,32,42,52,62}

![The same mountain photo in six blue frames, two per row: 'FitWidth' leaves space at the bottom, 'FitHeight' on the right, 'Contain' shows the whole photo in both frames, 'Cover' cuts off the top and bottom, 'Stretch' flattens the photo.](/api-reference/image-scaling.webp){.example}

::: danger
When another method stands between the size and `Image`, choose the scaling yourself. By default, the image then fills the width, and if it is too tall for the area, a layout exception is thrown.
:::


::: info Obsolete API in 2026.12
| Obsolete                                            | Use instead                             |
|-----------------------------------------------------|-----------------------------------------|
| `container.Image("logo.png").FitArea()`             | `container.Image("logo.png").Contain()` |
| `container.Image("logo.png").FitUnproportionally()` | `container.Image("logo.png").Stretch()` |
:::
