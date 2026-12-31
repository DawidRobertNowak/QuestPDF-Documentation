# Font management

By default, QuestPDF uses the bundled `Lato` and any fonts deployed with your application or registered in code, but not those installed in the operating system.


## Library default font

To ensure successful document generation, QuestPDF uses and includes the `Lato` font version 2.015 by default.
It supports the Latin, Greek and Cyrillic scripts.
For other writing systems, please refer to the [covering additional languages](#covering-additional-languages) section.

::: tip
[Lato](https://www.latofonts.com) is a sans-serif typeface family created in 2010 by Warsaw-based designer Łukasz Dziedzic. Its name means “summer” in Polish.

It is available under the [SIL Open Font License, Version 1.1](https://openfontlicense.org).

You can download it from the [Adobe Fonts website](https://fonts.adobe.com/fonts/lato).
:::


## Automatic local font registration

QuestPDF automatically loads all font files from the deployment directory and its subdirectories.
To copy them there during the build, add this to the `.csproj` file:

```xml
<ItemGroup>
  <None Update="Fonts\**\*" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

### Custom directory

To search a different location instead, set its path at application startup. Use `null` to turn off automatic loading.

```csharp
QuestPDF.Settings.FontDiscoveryPath =
    Path.Combine(AppContext.BaseDirectory, "Fonts");
```

::: warning
A relative path depends on the current working directory. If the location does not exist, no exception is thrown.
:::

## Manual font registration

Use the `FontManager` class from the `QuestPDF.Drawing` namespace to register files yourself.
Please perform this operation only once, before generating any documents.

| Method                               | Font source                                          |
|--------------------------------------|------------------------------------------------------|
| **RegisterFontFromFile**             | A single file                                        |
| **RegisterFontsFromDirectory**       | A directory, searched recursively                    |
| **RegisterFontFromStream**           | A `Stream`                                           |
| **RegisterFontFromBinaryData**       | A `byte[]` array                                     |
| **RegisterFontFromEmbeddedResource** | A resource embedded in an assembly                   |

Family names and attributes are read directly from the registered files.
Use that name to reference the font in your document:

```csharp
// at application startup
FontManager.RegisterFontFromFile("Fonts/LibreBarcode39-Regular.ttf");

// during document generation
container
    .Text("*QuestPDF*")
    .FontFamily("Libre Barcode 39") // the family name stored in the file
    .FontSize(64);
```

A font stored inside the assembly needs the `EmbeddedResource` build action:

```xml
<ItemGroup>
  <EmbeddedResource Include="Fonts\NotoEmoji-Regular.ttf" />
</ItemGroup>
```

Refer to the resource by the project's root namespace, folder and file name, separated by dots:

```csharp
FontManager.RegisterFontFromEmbeddedResource(
    "YourApplication.Fonts.NotoEmoji-Regular.ttf");
```

When the file belongs to another project, pass its assembly as the first argument.


## System font registration

System fonts are installed on the machine that hosts your application, for example in `C:\Windows\Fonts` on Windows or `/usr/share/fonts` on Linux.
When the following setting is enabled, they can also be referenced by family name:

```csharp
// false by default
QuestPDF.Settings.UseSystemFonts = true;
```

::: warning
We recommend deploying the required font files with your application instead.
Available families differ between machines, and a minimal environment such as an Alpine-based container may have none at all.
As a result, a document that renders correctly during development can look different or fail to generate in production.
:::


## Inspecting available fonts

To determine which fonts are available during PDF generation, inspect them with the following methods:

```csharp
// bundled, discovered automatically or registered manually
foreach (var font in FontManager.GetRegisteredFonts())
    Console.WriteLine(font.FamilyName);

// installed in the operating system
foreach (var font in FontManager.GetSystemFonts())
    Console.WriteLine(font.FamilyName);
```

Both methods return `FontInfo` records with the family and PostScript names, the weight and flags for italic and variable styles.

`GetSystemFonts` works regardless of the setting described above.


## Covering additional languages

For scripts beyond Latin, Greek and Cyrillic, such as Chinese, Japanese, Korean, Arabic, Hebrew, Thai or emoji, we recommend deploying the free and open-source [Google Noto](https://fonts.google.com/noto) fonts with your application and configuring them as a fallback in the default text style of the document.

```csharp
page.DefaultTextStyle(style => style
    .FontFamily("Lato", "Noto Sans Arabic", "Noto Sans SC", "Noto Emoji"));
```

Most scripts have a separate family, such as `Noto Sans SC` for Simplified Chinese.

Learn more in the [font fallback](/api-reference/text/text-style.md#font-fallback) section.


## Missing font families

When the content references an unavailable font family, QuestPDF throws the `DocumentDrawingException`.
The message names the missing and registered ones and suggests solutions, helping you catch incomplete deployments before a PDF reaches the recipient.

This applies to every family on the fallback list, even when the text does not need it.

```csharp
// enabled by default
QuestPDF.Settings.ThrowOnMissingFontFamilies = true;
```

When this setting is disabled, document generation continues silently and text is rendered with the first available family from the fallback list, or with another registered font when none matches.


## Missing bold and italic

Each weight and italic variant of a font usually comes in a separate file.
When one is missing, QuestPDF simulates it by thickening or slanting the letters, without throwing an exception.
This covers `SemiBold` and heavier weights. `Light` and `Medium` have no visible effect.

In the example below, only the regular file of JetBrains Mono is registered:

<<< @/snippets/font-management/simulated-styles.cs

![Three lines of monospaced text: regular, artificially thickened and artificially slanted.](/api-reference/font-simulated-styles.webp){.example}

The result differs from the design of the real font, so deploy a file for each weight and style you use.


## Missing text glyphs

A font covers only a subset of the Unicode range, so it may lack non-Latin characters or special symbols such as emojis.
When neither the selected family nor any of its fallbacks provides a glyph, QuestPDF throws the `DocumentDrawingException`.
The message lists the missing characters and the fonts involved.

After the selected fallbacks, QuestPDF also checks Lato, and then the installed fonts when `UseSystemFonts` is enabled. A character found there does not cause an exception, but may look different from the rest of the text.

```csharp
// enabled by default
QuestPDF.Settings.ThrowOnMissingTextGlyphs = true;
```

When this setting is disabled, the PDF file shows placeholder characters instead.


::: info Obsolete API in 2026.9
| Obsolete                           | Use instead                  |
|------------------------------------|------------------------------|
| `UseEnvironmentFonts`              | `UseSystemFonts`             |
| `CheckIfAllTextGlyphsAreAvailable` | `ThrowOnMissingTextGlyphs`   |
| `FontDiscoveryPaths`               | `RegisterFontsFromDirectory` |
| `RegisterFont`                     | `RegisterFontFromStream`     |
| `RegisterFontWithCustomName`       | `RegisterFontFromStream`     |
| `Fonts.Arial`                      | `"Arial"`                    |
:::
