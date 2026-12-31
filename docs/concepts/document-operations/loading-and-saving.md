---
outline: false
---

# Loading and saving

Every operation starts with `Load` and ends with `Save`. Between them, you can chain any number of changes, described on the other pages of this section:

<<< @/snippets/document-operation/load.cs

The result may replace the loaded file. When the operation fails, the existing file stays unchanged.

When the file is protected, provide its password. The result stays protected, unless you [decrypt](/concepts/document-operations/security.md#document-decryption) it:

<<< @/snippets/document-operation/load-protected.cs{2}


## Working in memory

Files on the disk are not required: every method that accepts a path also has a version for a byte array. All examples in this section can therefore be used in both ways.

In the example below, a document generated with QuestPDF is changed without creating any file:

<<< @/snippets/document-operation/in-memory.cs{10,13,15}

When you use `DocumentOverlay` or `DocumentAttachment`, set `FileContent` instead of `FilePath`. An attachment then requires `AttachmentName` too.

The result can be written to a stream as well, by passing it to the `Save` method. In a web application, use the byte array instead: writing to the stream is synchronous, which ASP.NET Core does not allow by default.


## Document linearization

Linearization creates web-optimized output files. A compliant PDF reader can begin displaying such a file before it is entirely downloaded:

<<< @/snippets/document-operation/linearize.cs{3}


::: info Obsolete API in 2027.1
| Obsolete                        | Use instead                           |
|---------------------------------|---------------------------------------|
| `LoadFile("a.pdf")`             | `Load("a.pdf")`                       |
| `LoadFile("a.pdf", "password")` | `Load("a.pdf", password: "password")` |
:::
