DocumentOperation
    .LoadFile("protected.pdf", "password")
    .Decrypt()
    .Save("decrypted.pdf");
