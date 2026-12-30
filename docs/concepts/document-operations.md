# PDF operations

The `DocumentOperation` class changes existing PDF files: it can select pages, merge files, add overlays and attachments, or encrypt the content. The files do not have to be created with QuestPDF.

::: info
Features presented on this page are created using the [qpdf](https://github.com/qpdf/qpdf) library, available under the "Apache-2.0" license.
We extend our thanks to the authors of qpdf for their contributions to the open-source community.

The code of the qpdf library has been extended by QuestPDF to support important PDF/A-3b compliance requirements as well as the ZUGFeRD metadata extension.
:::


## Loading documents

Every operation starts with `LoadFile` and ends with `Save`. Between them, you can chain any number of changes:

<<< @/snippets/document-operation/load.cs

When the file is protected, provide its password:

<<< @/snippets/document-operation/load-protected.cs{2}

The result stays protected with the same password, unless you [decrypt](#document-decryption) it.

::: danger
Always save to a new file. `Save` deletes the target before it reads the source, so when both paths are the same, the document is lost.
:::


## Page selection

The `TakePages` method selects pages, in the given order:

<<< @/snippets/document-operation/take-pages.cs{3}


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

The `MergeFile` method adds pages from another file at the end of the document:

<<< @/snippets/document-operation/merge.cs{3,4}

To merge only some pages, select them in both files:

<<< @/snippets/document-operation/merge-selected.cs{3,4}

`MergeFile` does not accept a password, so a protected file has to be [decrypted](#document-decryption) first.

::: tip
To merge documents generated with QuestPDF, and keep a common page numbering, see [Merging documents](/concepts/merging-documents.md).
:::


## Overlays and underlays

The `OverlayFile` method draws pages of another file on top of the document, for example a watermark. The `UnderlayFile` method draws them beneath the content, and has the same options.

<<< @/snippets/document-operation/overlay.cs{3,6}

<div class="sheets">

![The first page of a document with a large, semi-transparent word DRAFT on top of the text.](/patterns-and-practices/document-operation-overlay-0.webp){.example}
![The second page, with the same word DRAFT.](/patterns-and-practices/document-operation-overlay-1.webp){.example}

</div>

::: warning
By default, each page of the overlay is used only once. Without `RepeatSourcePages`, a watermark file with a single page covers only the first page of the document.
:::


<div id="configuration-options"></div>

| Option                | Description                                                                     |
|-----------------------|---------------------------------------------------------------------------------|
| **FilePath**          | Path to the file with the overlay.                                              |
| **TargetPages**       | Which pages of the document are covered. All by default.                        |
| **SourcePages**       | Which pages of the overlay file are used, one after another. All by default.    |
| **RepeatSourcePages** | Which pages of the overlay file are repeated when the source pages run out.     |


## Document encryption

The `Encrypt` method protects the document with passwords, and decides what a person who opens it is allowed to do:

<<< @/snippets/document-operation/encrypt.cs{3,5,6,7,8}


### Base encryption settings

| Setting           | Description                                                                                         |
|-------------------|-----------------------------------------------------------------------------------------------------|
| **UserPassword**  | Opens the document with the restrictions applied. Without it, everyone can open the file.           |
| **OwnerPassword** | Gives full access to the document. Required, and should be different from the user password.         |


### Encryption types and permissions

There are three types of encryption: `Encryption256Bit`, `Encryption128Bit` and `Encryption40Bit`. Use the first one, unless the document has to open in a very old PDF reader.

All permissions are enabled by default, so set only those you want to change:

| Permission                 | Description                                                       | Not in 40-bit |
|----------------------------|-------------------------------------------------------------------|:-------------:|
| **AllowPrinting**          | Printing the document.                                            |               |
| **AllowContentExtraction** | Copying text and graphics.                                        |               |
| **AllowModification**      | Changing the content. Independent of the three permissions below. |               |
| **AllowAnnotation**        | Adding and changing annotations.                                  |               |
| **AllowFillingForms**      | Filling in form fields.                                           | ✓             |
| **AllowAssembly**          | Inserting, rotating and deleting pages, creating bookmarks.       | ✓             |
| **EncryptMetadata**        | Also encrypts the metadata of the document.                       | ✓             |

::: warning
Permissions are only a request to the PDF reader. Anyone who can open the file is also able to remove them, so protect confidential content with a user password.
:::


## Document decryption

The `Decrypt` method removes the password and all restrictions:

<<< @/snippets/document-operation/decrypt.cs{3}

Digitally signed files may have restrictions as well. The `RemoveRestrictions` method removes them, but the signatures become invalid:

<<< @/snippets/document-operation/remove-restrictions.cs{3}


## File attachments

The `AddAttachment` method places any file inside the PDF:

<<< @/snippets/document-operation/attachment.cs{3}

| Option               | Description                                                                              |
|----------------------|------------------------------------------------------------------------------------------|
| **FilePath**         | Path to the attached file. The only required option.                                     |
| **AttachmentName**   | Name shown to the user. By default, the name of the file.                                |
| **Description**      | Text displayed by some PDF viewers.                                                      |
| **MimeType**         | Type of the content, such as `text/csv`. By default, based on the file extension.        |
| **CreationDate**     | By default, taken from the file.                                                         |
| **ModificationDate** | By default, taken from the file.                                                         |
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

<<< @/snippets/document-operation/metadata.cs{12,24}


<div id="advanced-examples"></div>

## Combining multiple operations

All operations can be used together:

<<< @/snippets/document-operation/combined.cs
