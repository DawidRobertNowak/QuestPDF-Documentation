---
outline: false
---

# SVG

Places a vector graphic in the document. It stays sharp at any size, which makes it a good choice for logos and icons.

<<< @/snippets/image/svg-support.cs{5-7}

![The QuestPDF icon in three sizes, from small to large, all equally sharp.](/api-reference/image-svg.webp){.example}

<div id="basic-usage"></div>

The graphic can come from a file or from text with SVG content:

```csharp
// a file
container.Svg("logo.svg");

// text
var svgContent = File.ReadAllText("logo.svg");
container.Svg(svgContent);
```

::: details How to fix **FileNotFoundException**
A relative path works only when the file is copied to the folder with the built application. To do so, add this to your `.csproj` file:

```xml
<ItemGroup>
    <None Update="assets/logo.svg" CopyToOutputDirectory="PreserveNewest" />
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

Size and scaling work the same as in [Image](/api-reference/image/basics.md#image-size), but `Stretch` is not available.


## Preloading

When the same graphic appears many times, load it once to speed up generation:

```csharp
// load once
var logo = SvgImage.FromFile("logo.svg");

// use many times
container.Svg(logo);
```

To load the graphic from text, use `SvgImage.FromText`.


## Font support

Text inside an SVG uses the same fonts as the rest of the document. Fonts installed in the operating system work only when `QuestPDF.Settings.UseSystemFonts` is enabled. See [Font management](/api-reference/text/font-management.md) for other options.

::: warning
A missing font is replaced with another one without an exception, even when `ThrowOnMissingFontFamilies` or `ThrowOnMissingTextGlyphs` is enabled.
:::


## Limitations

Some SVG features are ignored without an error:

| Not supported                        | In the PDF           | Use instead                                  |
|--------------------------------------|----------------------|----------------------------------------------|
| CSS classes and variables, `<style>` | Shapes turn black    | Attributes such as `fill`, or inline `style` |
| `<symbol>`                           | Element missing      | A `<g>` inside `<defs>`                      |
| `<marker>`                           | No arrowheads        | A separate `<path>`                          |
| `<foreignObject>`                    | HTML content missing | A plain `<text>`                             |
| `feDropShadow`                       | No shadow            | A second shape with `feGaussianBlur`         |

Many design tools write CSS classes by default. If the colors are lost, choose presentation attributes in the export settings.

Shapes with a filter, such as blur, are saved as pixels. They lose sharpness when enlarged and make the file bigger.

::: warning
An SVG needs a `viewBox`, or both `width` and `height`. Otherwise it takes no space, so it disappears or covers other content.
:::


::: info Obsolete API in 2026.12
| Obsolete                              | Use instead                           |
|---------------------------------------|---------------------------------------|
| `container.Svg("logo.svg").FitArea()` | `container.Svg("logo.svg").Contain()` |
:::
