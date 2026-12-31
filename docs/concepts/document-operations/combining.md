---
outline: false
---

# Combining operations

All changes to a PDF file can be made in a single chain of calls:

<<< @/snippets/document-operation/combined.cs


## Order of calls

Most methods can be used in any order. For example, the overlay covers the appended pages even when `Merge` is called after `AddOverlay`. The exceptions are:

- [`Merge`](/concepts/document-operations.md#merging-pdf-files): files are added one after another.
- [`AddOverlay`](/concepts/document-operations/overlays.md) and [`AddUnderlay`](/concepts/document-operations/overlays.md): each next layer is drawn on top of the previous ones of the same type.
- [`Encrypt`](/concepts/document-operations/security.md) and [`Decrypt`](/concepts/document-operations/security.md): only the last call has an effect.
