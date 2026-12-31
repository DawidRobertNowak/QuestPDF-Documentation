---
outline: false
---

# PDF operations

The `DocumentOperation` class changes existing PDF files: it can select pages, merge files, add overlays and attachments, or encrypt the content. The files do not have to be created with QuestPDF.

<div id="loading-documents"></div>
<div id="document-linearization"></div>
<div id="page-selection"></div>
<div id="page-range-format"></div>
<div id="merging-documents"></div>
<div id="overlays-and-underlays"></div>
<div id="configuration-options"></div>
<div id="document-encryption"></div>
<div id="base-encryption-settings"></div>
<div id="encryption-types-and-permissions"></div>
<div id="encryption-algorithms"></div>
<div id="permissions"></div>
<div id="document-decryption"></div>
<div id="digital-signatures"></div>
<div id="file-attachments"></div>
<div id="pdf-a-3b-compliant-attachment"></div>
<div id="attachment-relationships"></div>
<div id="xmp-metadata-extension"></div>
<div id="combining-multiple-operations"></div>
<div id="advanced-examples"></div>

| Page                                                                      | Operations                                                  |
|---------------------------------------------------------------------------|-------------------------------------------------------------|
| [Loading and saving](/concepts/document-operations/loading-and-saving.md) | Files, byte arrays, passwords and web optimization.         |
| [Page selection](/concepts/document-operations/page-selection.md)         | Extracting, removing and reordering pages.                  |
| [Merging PDF files](/concepts/document-operations/merging.md)             | Several files in one.                                       |
| [Overlays and underlays](/concepts/document-operations/overlays.md)       | Watermarks and letterheads.                                 |
| [Security](/concepts/document-operations/security.md)                     | Encryption, permissions, decryption and digital signatures. |
| [Attachments](/concepts/document-operations/attachments.md)               | Files inside the PDF and XMP metadata.                      |
| [Combining operations](/concepts/document-operations/combining.md)        | Several changes at once, and the order of calls.            |
| [ZUGFeRD / Factur-X](/examples/zugferd.md)                                | Electronic invoices.                                        |

::: info
All these features are created using the [qpdf](https://github.com/qpdf/qpdf) library, available under the "Apache-2.0" license.
We extend our thanks to the authors of qpdf for their contributions to the open-source community.

The code of the qpdf library has been extended by QuestPDF to support important PDF/A-3b compliance requirements as well as the ZUGFeRD metadata extension.
:::
