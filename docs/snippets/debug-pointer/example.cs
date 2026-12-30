container.Column(column =>
{
    column.Item()
        .DebugPointer("Product name")
        .Text("Laptop");

    column.Item()
        .DebugPointer("Product image")
        .Height(2000)
        .Placeholder();
});
