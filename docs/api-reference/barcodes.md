---
outline: false
---

# Barcodes and QR codes

QuestPDF can display codes created by any library that exports SVG. They stay sharp at any size, so they are easy to scan.

The examples below use [ZXing.Net](https://github.com/micjahn/ZXing.Net), a free library with an Apache 2.0 license. Install it separately:

```bash
dotnet add package ZXing.Net
```


## Barcode

<<< @/snippets/barcode/barcode-example.cs{24,36}

![A product name and ID on a grey background, with a barcode on a white box to the right and the number 1234 5670 under it.](/api-reference/barcode.webp){.example}

EAN-8 accepts exactly 7 digits. The eighth, used to detect scanning errors, is added automatically.


## QR code

<<< @/snippets/barcode/qrcode-example.cs{22,34}

![A text with a link to the QuestPDF website and a QR code on a white box to the right.](/api-reference/qrcode.webp){.example}

::: warning
Letters outside the Latin alphabet, as well as some accented ones, are replaced without an error. To keep them, set the encoding before calling `Write`:

```csharp
writer.Options.Hints[ZXing.EncodeHintType.CHARACTER_SET] = "UTF-8";
```
:::


<div id="supported-formats"></div>

## Other formats

To create a different code, change the `Format` property:

| Type         | Formats                                  |
|--------------|------------------------------------------|
| **Products** | UPC-A, UPC-E, EAN-8, EAN-13              |
| **Industry** | Code 39, Code 93, Code 128, Codabar, ITF |
| **2D**       | QR Code, Data Matrix, Aztec, PDF 417     |

Each format accepts different content. Unsupported characters or a wrong length cause an exception. See [Barcode Contents](https://github.com/zxing/zxing/wiki/Barcode-Contents) for details.


## Scanning

The code itself has no background. Place it on white or another light color, and leave the empty margin around it.

Long content makes the lines thinner. If the code does not scan, make it larger or shorten the text.
