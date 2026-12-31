# PDF operations

The `DocumentOperation` class changes existing PDF files: it can select pages, merge files, add overlays and attachments, or encrypt the content. The files do not have to be created with QuestPDF.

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

This page describes the basics. The other operations have separate pages:

| Page                                                                | Operations                                                  |
|---------------------------------------------------------------------|-------------------------------------------------------------|
| [Overlays and underlays](/concepts/document-operations/overlays.md) | Watermarks and letterheads.                                 |
| [Security](/concepts/document-operations/security.md)               | Encryption, permissions, decryption and digital signatures. |
| [Attachments](/concepts/document-operations/attachments.md)         | Files inside the PDF and XMP metadata.                      |
| [Combining operations](/concepts/document-operations/combining.md)  | Several changes at once, and the order of calls.            |
| [ZUGFeRD / Factur-X](/examples/zugferd.md)                          | Electronic invoices.                                        |

::: info
All these features are created using the [qpdf](https://github.com/qpdf/qpdf) library, available under the "Apache-2.0" license.
We extend our thanks to the authors of qpdf for their contributions to the open-source community.

The code of the qpdf library has been extended by QuestPDF to support important PDF/A-3b compliance requirements as well as the ZUGFeRD metadata extension.
:::


## Loading documents

Every operation starts with `Load` and ends with `Save`. Between them, you can chain any number of changes. In the example below, pages of another file are added at the end:

<<< @/snippets/document-operation/load.cs

The result may replace the loaded file. When the operation fails, the existing file stays unchanged.

A document can also be loaded from a byte array. `Save` without a path returns the result in the same form:

<<< @/snippets/document-operation/in-memory.cs{4,6}

When the file is protected, provide its password. The result stays protected, unless you [decrypt](/concepts/document-operations/security.md#document-decryption) it:

<<< @/snippets/document-operation/load-protected.cs{2}


## Page selection

To use only some pages, provide them in the desired order:

<<< @/snippets/document-operation/take-pages.cs{2}


<div id="page-range-format"></div>

The same format is used in all operations where pages are selected:

| Example         | Selected pages                                                |
|-----------------|---------------------------------------------------------------|
| `1,6,4`         | 1, 6 and 4, in this order                                     |
| `3-7`           | From 3 to 7                                                   |
| `7-3`           | From 7 to 3, in descending order                              |
| `z`             | The last one                                                  |
| `r2`            | The second from the end                                       |
| `r3-r1`         | The last three                                                |
| `1-z`           | All                                                           |
| `z-1`           | All, in descending order                                      |
| `1-10,x3-4`     | From 1 to 10, without 3 and 4                                 |
| `1-z:odd`       | Every second one, starting from the first in the range        |
| `1-z:even`      | Every second one, starting from the second in the range       |

A number higher than the last page throws an exception.


<div id="merging-documents"></div>

## Merging PDF files

The `Merge` method adds pages from another file at the end of the document. They can be selected in the [same way](#page-selection) as when loading:

<<< @/snippets/document-operation/merge.cs{3,4}

When the number of files is not known in advance, call `Merge` in a loop:

<<< @/snippets/document-operation/merge-many.cs{4,8,10}

A protected file requires the `password` argument. Its encryption is not carried over. To set a password for the result, see [Security](/concepts/document-operations/security.md).

::: tip
To merge documents while generating them with QuestPDF, for example to number all pages continuously, see [Merging documents](/concepts/merging-documents.md).
:::


## Document linearization

Linearization creates web-optimized output files. A compliant PDF reader can begin displaying such a file before it is entirely downloaded:

<<< @/snippets/document-operation/linearize.cs{3}


::: info Obsolete API in 2027.1
| Obsolete                        | Use instead                           |
|---------------------------------|---------------------------------------|
| `LoadFile("a.pdf")`             | `Load("a.pdf")`                       |
| `LoadFile("a.pdf", "password")` | `Load("a.pdf", password: "password")` |
| `TakePages("1-3")`              | `Load("a.pdf", "1-3")`                |
| `MergeFile`                     | `Merge`                               |
:::
