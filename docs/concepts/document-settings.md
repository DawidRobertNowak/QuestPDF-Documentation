# Settings

Some settings belong to a single document, for example the quality of its images. Others work globally, such as the source of fonts.


## Document settings

Call the methods below inside `Document.Create`, next to `document.Page`:

<<< @/snippets/document-settings/example.cs{4-6}

In a class that implements `IDocument`, use them in the `Compose` method.

| Method                               | Description                                                                                                        | Default       |
|--------------------------------------|--------------------------------------------------------------------------------------------------------------------|---------------|
| **PDFA_Conformance**                 | Compliance with PDF/A, the standard for long-term archiving.                                                       | `None`        |
| **PDFUA_Conformance**                | Compliance with PDF/UA, the accessibility standard. Requires the `Title` and `Language` of the document.           | `None`        |
| **CompressDocument**                 | Whether to reduce the file size, at the cost of a slightly longer generation.                                      | `true`        |
| **ImageCompressionQuality**          | From `VeryLow` to `Best`. A lower value makes the file smaller, but images less accurate.                          | `High`        |
| **ImageRasterDpi**                   | Resolution of images, and of elements that PDF cannot store as vector graphics, such as blurred shadows.           | `288`         |
| **ContentDirectionFromRightToLeft**  | Arranges the content for languages such as Arabic or Hebrew. A page can override it.                               | Left to right |

To learn more, see [Image optimization](/api-reference/image/optimization.md) and [Content direction](/api-reference/content-direction.md).

A password is not a setting: it is added to the generated file. See [Security](/concepts/document-operations/security.md) for an example.

::: warning
`Document.Merge` ignores the settings of the combined documents, except for the content direction. Provide the final ones after merging, with the `WithSettings` method. See [Merging documents](/concepts/merging-documents.md).
:::


### PDF/A conformance levels

The name of each level consists of a number and a letter, for example `PDFA_3B`.

| Part of the name | Meaning                                                                                   |
|------------------|-------------------------------------------------------------------------------------------|
| **2**            | Only other PDF/A files can be attached.                                                   |
| **3**            | Files of any type can be attached, for example an invoice in the XML format.              |
| **B**            | The document looks the same on every device.                                              |
| **U**            | As above, and its text can be reliably searched and copied.                               |
| **A**            | As above, and the content is described with tags, for example for screen readers.         |

Files are attached after generating the document. See [Attachments](/concepts/document-operations/attachments.md) for an example.

Level A and PDF/UA require additional information about the content. See [Accessibility](/concepts/accessibility.md) for an example.

::: warning
Changing a generated file can break its compliance, for example when a merged file or an overlay does not meet the same standard. QuestPDF does not check it, so validate the final document with an external tool such as [veraPDF](https://verapdf.org/).

With PDF/A or PDF/UA, each generated file is slightly different, even when the document and its dates stay the same. Keep this in mind when comparing files, for example by their hash.
:::


## Global settings

The static `QuestPDF.Settings` class configures the entire application. Set its properties once at startup, before generating the first document:

```csharp
QuestPDF.Settings.License = LicenseType.Community;
QuestPDF.Settings.EnableDetailedLayoutErrors = true;
```

| Property                       | Description                                                                                                                       | Default               |
|--------------------------------|-----------------------------------------------------------------------------------------------------------------------------------|-----------------------|
| **License**                    | Required. See [License configuration](/license/configuration.md).                                                                 |                       |
| **FontDiscoveryPath**          | The directory from which [fonts](/api-reference/text/font-management.md) are loaded automatically.                                | Application directory |
| **UseSystemFonts**             | Whether to use [fonts installed on the system](/api-reference/text/font-management.md#system-font-registration).                  | `false`               |
| **ThrowOnMissingFontFamilies** | Whether to throw an exception when a [font family](/api-reference/text/font-management.md#missing-font-families) is unavailable.  | `true`                |
| **ThrowOnMissingTextGlyphs**   | Whether to throw an exception when no font contains a [character](/api-reference/text/font-management.md#missing-text-glyphs).    | `true`                |
| **EnableDetailedLayoutErrors** | Whether [layout errors](/concepts/generating-output.md#layout-errors) show the element that most likely causes the problem.       | `false`               |
| **EnableCaching**              | Faster generation, at the cost of slightly higher memory usage.                                                                   | `true`                |
| **TemporaryStoragePath**       | The directory for temporary files. Set it when the application is not allowed to write to the default one.                         | System directory      |


::: info Obsolete API in 2026.9 and 2027.1
| Obsolete                                        | Use instead                                  |
|-------------------------------------------------|----------------------------------------------|
| `.WithSettings(...)` after `Document.Create`    | Methods inside `Document.Create`, as above   |
| `QuestPDF.Settings.EnableDebugging`             | `QuestPDF.Settings.EnableDetailedLayoutErrors` |
:::
