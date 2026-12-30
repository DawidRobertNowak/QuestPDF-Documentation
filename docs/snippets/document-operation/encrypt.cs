DocumentOperation
    .LoadFile("document.pdf")
    .Encrypt(new DocumentOperation.Encryption256Bit
    {
        UserPassword = "user-password",
        OwnerPassword = "owner-password",
        AllowPrinting = false,
        AllowContentExtraction = false
    })
    .Save("encrypted.pdf");
