# PDF operations

The `DocumentOperation` class changes existing PDF files: it can select pages, merge files, add overlays and attachments, or encrypt the content. The files do not have to be created with QuestPDF.

::: info
Features presented on this page are created using the [qpdf](https://github.com/qpdf/qpdf) library, available under the "Apache-2.0" license.
We extend our thanks to the authors of qpdf for their contributions to the open-source community.

The code of the qpdf library has been extended by QuestPDF to support important PDF/A-3b compliance requirements as well as the ZUGFeRD metadata extension.
:::


## Loading documents

Every operation starts with `Load` and ends with `Save`. Between them, you can chain any number of changes:

<<< @/snippets/document-operation/load.cs

The result may replace the loaded file. When the operation fails, the existing file stays unchanged.

A document can also be loaded from a byte array. `Save` without a path returns the result in the same form:

<<< @/snippets/document-operation/in-memory.cs{4,6}

When the file is protected, provide its password. The result stays protected, unless you [decrypt](#document-decryption) it:

<<< @/snippets/document-operation/load-protected.cs{2}


## Page selection

To use only some pages, provide them in the desired order:

<<< @/snippets/document-operation/take-pages.cs{2}


<div id="page-range-format"></div>

The same format is used everywhere on this page where pages are selected:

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


## Document linearization

Linearization creates web-optimized output files. A compliant PDF reader can begin displaying such a file before it is entirely downloaded:

<<< @/snippets/document-operation/linearize.cs{3}


## Merging documents

The `Merge` method adds pages from another file at the end of the document:

<<< @/snippets/document-operation/merge.cs{3,4}

When the number of files is not known in advance, call `Merge` in a loop:

<<< @/snippets/document-operation/merge-many.cs{4,8,10}

To merge only some pages, select them in each file:

<<< @/snippets/document-operation/merge-selected.cs{2,3}

A protected file requires the `password` argument. Its encryption is not carried over, so call `Encrypt` when the result should be protected as well.

::: tip
To merge documents generated with QuestPDF, and keep a common page numbering, see [Merging documents](/concepts/merging-documents.md).
:::


## Overlays and underlays

The `AddOverlay` method draws pages of another file on top of the document, so they may cover its content. With `AddUnderlay`, they are placed beneath it instead.

In the example below, the same watermark is added in both ways:

<<< @/snippets/document-operation/overlay.cs{4,10}

<div class="sheets">

![The overlay: the large word DRAFT, written diagonally across the page, covers a part of the text.](/patterns-and-practices/document-operation-overlay.webp){.example}
![The underlay: the same word is behind the text, which can be read in full.](/patterns-and-practices/document-operation-underlay.webp){.example}

</div>

A file with a single page, such as this watermark, is repeated on the entire document. Pages of a longer file are used one after another, each only once.

::: tip
To keep the text readable under an overlay, use a semi-transparent color in the watermark. An underlay is not visible behind images and filled backgrounds.
:::


### Configuration options

To decide which pages are covered, use `DocumentOverlay`. In the example below, the watermark is omitted on the first page:

<<< @/snippets/document-operation/overlay-options.cs{3,6}

| Option                   | Description                                                                                  |
|--------------------------|----------------------------------------------------------------------------------------------|
| **FilePath**             | Path to the file with the overlay.                                                           |
| **FileContent**          | The overlay as a byte array, instead of the path.                                            |
| **TargetPages**          | Which pages of the result are covered, including merged ones. All by default.                |
| **SourcePages**          | Which pages of the overlay file are used, one after another. All by default.                 |
| **RepeatingSourcePages** | Which pages of the overlay file are repeated, after those from `SourcePages`.                |
| **Password**             | Required when the overlay file is protected.                                                 |


## Document encryption

The `Encrypt` method protects the document with passwords, and decides what a person who opens it is allowed to do:

<<< @/snippets/document-operation/encrypt.cs{3,5,6,7,8}


### Base encryption settings

| Setting           | Description                                                                                         |
|-------------------|-----------------------------------------------------------------------------------------------------|
| **UserPassword**  | Required to open the document. When not set, everyone can open the file.                            |
| **OwnerPassword** | Opens the document without any restrictions, so it is useful only when some permissions are disabled. Should be different from the user password. Random by default. |
| **Algorithm**     | Strength of the encryption, described below.                                                        |


<div id="encryption-types-and-permissions"></div>

### Encryption algorithms

| Algorithm                                | Description                                                                                       |
|------------------------------------------|---------------------------------------------------------------------------------------------------|
| **`DocumentEncryptionAlgorithm.Aes256`** | 256-bit key. Recommended and used by default.                                                     |
| **`DocumentEncryptionAlgorithm.Aes128`** | 128-bit key. Weaker, only for software or devices that cannot open the first one, such as some printers. |


### Permissions

The user password decides who can open the document, and permissions limit what that person can do with it. All of them are enabled by default, so set only those you want to change:

| Permission                 | Description                                                       |
|----------------------------|-------------------------------------------------------------------|
| **AllowPrinting**          | Printing the document.                                            |
| **AllowContentExtraction** | Copying text and graphics.                                        |
| **AllowModification**      | Changing the content. Independent of the three permissions below. |
| **AllowAnnotation**        | Adding and changing annotations.                                  |
| **AllowFillingForms**      | Filling in form fields.                                           |
| **AllowAssembly**          | Inserting, rotating and deleting pages, creating bookmarks.       |

The `EncryptMetadata` option, also enabled by default, decides whether the metadata of the document is encrypted.

::: warning
Permissions are only a request to the PDF reader. Anyone who can open the file is also able to remove them, so protect confidential content with a user password.
:::


## Document decryption

The `Decrypt` method removes the password and all restrictions:

<<< @/snippets/document-operation/decrypt.cs{3}


## Digital signatures

Saving a document always makes its digital signatures invalid. The `RemoveSignatures` method removes them, so that the document can be edited again:

<<< @/snippets/document-operation/remove-signatures.cs{3}

The visual appearance of each signature stays on the page.


## File attachments

The `AddAttachment` method places any file inside the PDF:

<<< @/snippets/document-operation/attachment.cs{3}

| Option               | Description                                                                              |
|----------------------|------------------------------------------------------------------------------------------|
| **FilePath**         | Path to the attached file.                                                               |
| **FileContent**      | The attachment as a byte array, instead of the path. Requires `AttachmentName`.          |
| **AttachmentName**   | Name shown to the user. By default, the name of the file.                                |
| **Description**      | Text displayed by some PDF viewers.                                                      |
| **MimeType**         | Type of the content, such as `text/csv`. By default, based on the file extension.        |
| **CreationDate**, **ModificationDate** | By default, taken from the file. For a byte array, the current time.   |
| **Key**              | Identifier inside the PDF. By default, the name of the file.                             |
| **Replace**          | Whether to replace an attachment with the same key. Enabled by default.                  |
| **Relationship**     | How the file is related to the document. Required by PDF/A-3b.                           |


### PDF/A-3b compliant attachment

The PDF/A-3b standard requires that each attachment describes its relationship to the document:

<<< @/snippets/document-operation/attachment-pdfa.cs{7}


<div id="attachment-relationships"></div>

| Relationship    | Description                                                         |
|-----------------|---------------------------------------------------------------------|
| **Data**        | Data presented in the document, for example in a table or a chart.  |
| **Source**      | The file from which the document was created.                       |
| **Alternative** | The same content in another format, for example XML.                |
| **Supplement**  | Additional resources.                                               |
| **Unspecified** | No specific relationship.                                           |


## XMP metadata extension

The `ExtendMetadata` method adds content to the XMP metadata, within the `rdf:Description` tag. It is useful for compliance standards or industry-specific metadata. See [ZUGFeRD](/examples/zugferd.md) for an example.

::: warning
Please ensure that the document is PDF/A-3b compliant before extending its metadata.
:::

<<< @/snippets/document-operation/metadata.cs{22}


<div id="advanced-examples"></div>

## Combining multiple operations

All operations can be used together:

<<< @/snippets/document-operation/combined.cs

The order of calls usually does not matter. For example, the overlay covers the appended pages even when `Merge` is called after `AddOverlay`. The exceptions are:

- `Merge`: files are added one after another.
- `AddOverlay` and `AddUnderlay`: each next layer is drawn on top of the previous ones of the same type.
- `Encrypt` and `Decrypt`: only the last call has an effect.


::: info Obsolete API in 2027.1
| Obsolete                                                     | Use instead                             |
|--------------------------------------------------------------|-----------------------------------------|
| `LoadFile("a.pdf")`                                          | `Load("a.pdf")`                         |
| `LoadFile("a.pdf", "password")`                              | `Load("a.pdf", password: "password")`   |
| `TakePages("1-3")`                                           | `Load("a.pdf", "1-3")`                  |
| `MergeFile`                                                  | `Merge`                                 |
| `OverlayFile`, `UnderlayFile`                                | `AddOverlay`, `AddUnderlay` (see below) |
| `LayerConfiguration`                                         | `DocumentOverlay`                       |
| `RepeatSourcePages`                                          | `RepeatingSourcePages`                  |
| `Encryption256Bit`                                           | `DocumentEncryption`                    |
| `Encryption128Bit`                                           | `DocumentEncryption` with `Algorithm = DocumentEncryptionAlgorithm.Aes128` |
| `Encryption40Bit`, which can be broken within minutes        | `DocumentEncryption`                    |
| `RemoveRestrictions()`                                       | `Decrypt().RemoveSignatures()`          |
| `DocumentOperation.DocumentAttachment`                       | `DocumentAttachment`                    |
| `DocumentOperation.DocumentAttachmentRelationship`           | `DocumentAttachmentRelationship`        |

Without `SourcePages`, the old methods applied a single-page file only to the first page of the document, while the new ones repeat it on all pages. To keep the previous result, set `SourcePages = "1-z"`.
:::
