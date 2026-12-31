---
outline: false
---

# Attachments

A PDF file can contain other files, for example the data presented in the document. To learn how to load and save files, see [Loading and saving](/concepts/document-operations/loading-and-saving.md).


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
| **Relationship**     | How the file is related to the document. Required by PDF/A-3.                            |


<div id="pdf-a-3b-compliant-attachment"></div>

### Attachment relationships

The `Relationship` option explains why the file is attached. PDF/A-3 documents require it for each attachment.

Adding a file does not make the document compliant with PDF/A, so select the standard while generating it:

<<< @/snippets/document-operation/attachment-pdfa.cs{5,21}

| Relationship    | Description                                                         |
|-----------------|---------------------------------------------------------------------|
| **Data**        | Data presented in the document, for example in a table or a chart.  |
| **Source**      | The file from which the document was created.                       |
| **Alternative** | The same content in another format, for example XML.                |
| **Supplement**  | Additional resources.                                               |
| **Unspecified** | No specific relationship.                                           |

See [Settings](/concepts/document-settings.md#pdf-a-conformance-levels) for other PDF/A levels.


## XMP metadata extension

The `ExtendMetadata` method adds content to the XMP metadata. It is useful for compliance standards or industry-specific metadata. Place the content inside an `rdf:Description` tag, as in the example below.

::: warning
Please ensure that the document is [PDF/A-3b compliant](/concepts/document-settings.md#pdf-a-conformance-levels) before extending its metadata. This standard also requires a description of all custom properties. See [ZUGFeRD](/examples/zugferd.md) for a complete example.
:::

<<< @/snippets/document-operation/metadata.cs{22}


::: info Obsolete API in 2027.1
| Obsolete                                           | Use instead                      |
|----------------------------------------------------|----------------------------------|
| `DocumentOperation.DocumentAttachment`             | `DocumentAttachment`             |
| `DocumentOperation.DocumentAttachmentRelationship` | `DocumentAttachmentRelationship` |
:::
