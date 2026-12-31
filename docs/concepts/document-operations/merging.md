---
outline: false
---

# Merging PDF files

The `Merge` method adds pages from another file at the end of the document. To learn how to load and save files, see [Loading and saving](/concepts/document-operations/loading-and-saving.md).

::: tip
If you generate all the documents with QuestPDF, you can combine them without creating separate files. Their pages can then be numbered continuously. See [Merging documents](/concepts/merging-documents.md).
:::

By default, all pages are added. To use only some of them, provide their numbers in the format described in [Page selection](/concepts/document-operations/page-selection.md):

<<< @/snippets/document-operation/merge.cs{3,4}

When the number of files is not known in advance, call `Merge` in a loop:

<<< @/snippets/document-operation/merge-many.cs{4,8,10}

A protected file requires the `password` argument. Its encryption is not carried over. To set a password for the result, see [Security](/concepts/document-operations/security.md).


::: info Obsolete API in 2027.1
| Obsolete    | Use instead |
|-------------|-------------|
| `MergeFile` | `Merge`     |
:::
