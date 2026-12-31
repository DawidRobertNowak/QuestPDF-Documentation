DocumentOperation
    .Load("document.pdf")
    .Encrypt(new DocumentEncryption
    {
        UserPassword = "user-password",
        OwnerPassword = "owner-password",
        AllowPrinting = false,
        AllowContentExtraction = false
    })
    .Save("encrypted.pdf");
