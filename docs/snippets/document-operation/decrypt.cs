DocumentOperation
    .Load("protected.pdf", password: "password")
    .Decrypt()
    .Save("decrypted.pdf");
