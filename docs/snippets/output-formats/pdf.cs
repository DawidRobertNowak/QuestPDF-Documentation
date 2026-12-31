// save to a file
document.GeneratePdf("document.pdf");

// return as a byte array
byte[] pdf = document.GeneratePdf();

// write to a stream
using var stream = new MemoryStream();
document.GeneratePdf(stream);
