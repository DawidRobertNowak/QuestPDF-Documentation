---
outline: false
---

# ZUGFeRD / Factur-X

ZUGFeRD (Zentraler User Guide des Forums elektronische Rechnung Deutschland) is a German standard for electronic invoicing that combines PDF documents with embedded XML data. A person reads the PDF, while accounting software processes the XML. Factur-X is the French name of the same format.

Such an invoice must meet the following requirements:

- Comply with PDF/A-3.
- Include the invoice data as an attachment named `factur-x.xml`.
- Contain XMP metadata that describes this attachment.


## Required files

The example on this page uses two files:

| File                       | Content                                                                                      |
|----------------------------|----------------------------------------------------------------------------------------------|
| **`factur-x.xml`**         | The invoice data, different for each invoice. QuestPDF does not create it, so use your accounting software or a dedicated library. |
| **`zugferd-metadata.xml`** | The XMP metadata, shown below. It is the same for all invoices with the same profile.         |

A profile defines how detailed the data is. The `ConformanceLevel` in the metadata must match the one used in `factur-x.xml`, for example `BASIC`, `EN 16931` or `EXTENDED`.

The content of `zugferd-metadata.xml` for the `EN 16931` profile:

::: details Show the file
<<< @/snippets/zugferd/metadata.xml{2}
:::


## Creating the invoice

First, generate a PDF/A-3b document. Then, add both files to it:

<<< @/snippets/zugferd/example.cs{5,20,22,24}

QuestPDF does not compare the PDF with the XML, so make sure that both contain the same values.

For recipients outside Germany, the attachment may require a different `Relationship`, such as `Source` or `Data`. See [Attachments](/concepts/document-operations/attachments.md#attachment-relationships) for their meaning.

::: warning
ZUGFeRD comes in different versions with varying requirements. The file name and metadata from this page apply to ZUGFeRD 2.1 and later. Check that the XML and its profile match the version you need.
:::


## Validation

Before sending invoices to customers, check their compliance with external tools. Both listed below are free and open-source:

- [veraPDF](https://verapdf.org/) for PDF/A-3b,
- [Mustang Project](https://www.mustangproject.org/) for ZUGFeRD.

QuestPDF uses them in its automated tests. The results of other tools may differ.

::: tip
A complete project, including sample invoice data, is available on GitHub: [ZUGFeRD example](https://github.com/QuestPDF/QuestPDF/tree/main/src/dotnet/library/QuestPDF.ZUGFeRD).
:::
