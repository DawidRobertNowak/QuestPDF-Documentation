string[] files = ["invoice1.pdf", "invoice2.pdf", "invoice3.pdf"];

// load the first file
var operation = DocumentOperation.Load(files[0]);

// add the remaining ones
foreach (var file in files.Skip(1))
    operation.Merge(file);

operation.Save("invoices.pdf");
