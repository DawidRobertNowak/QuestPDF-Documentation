# Security

A PDF file can be protected with passwords, and its printing or copying restricted. To learn how to load and save files, see [Loading and saving](/concepts/document-operations/loading-and-saving.md).


## Document encryption

The `Encrypt` method protects the document with passwords, and decides what a person who opens it is allowed to do:

<<< @/snippets/document-operation/encrypt.cs{3,5,6,7,8}

To protect a document created with QuestPDF, first generate it, then open the result with `Load`.

PDF/A does not allow encryption, so a protected file no longer complies with this standard.


### Base encryption settings

| Setting           | Description                                                                                         |
|-------------------|-----------------------------------------------------------------------------------------------------|
| **UserPassword**  | Required to open the document. When not set, everyone can open the file.                            |
| **OwnerPassword** | Opens the document without any restrictions, so it is useful only when some permissions are disabled. Must differ from the user password when any permission is disabled. Random by default. |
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


::: info Obsolete API in 2027.1
| Obsolete                                              | Use instead                                                                |
|-------------------------------------------------------|----------------------------------------------------------------------------|
| `Encryption256Bit`                                    | `DocumentEncryption`                                                       |
| `Encryption128Bit`                                    | `DocumentEncryption` with `Algorithm = DocumentEncryptionAlgorithm.Aes128` |
| `Encryption40Bit`, which can be broken within minutes | `DocumentEncryption`                                                       |
| `RemoveRestrictions()`                                | `Decrypt().RemoveSignatures()`                                             |
:::
