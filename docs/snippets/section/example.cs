container.Column(column =>
{
    (string Name, string Meaning)[] terms =
    [
        ("Array",
            "A data structure that stores a fixed-size " +
            "sequence of elements, all of the same type, in a " +
            "contiguous block of memory. Arrays allow quick " +
            "access to elements using an index and are " +
            "commonly used to manage collections of data."),
        ("Bit",
            "The smallest unit of data in computing, " +
            "representing either a 0 or a 1. Multiple bits " +
            "are combined to form bytes, which are used to " +
            "store larger data values."),
        ("Byte",
            "A unit of digital information that consists of 8 " +
            "bits. A byte is commonly used to store a single " +
            "character of text, such as a letter or a number, " +
            "in computer memory.")
    ];

    column.Item().Text("Glossary").FontSize(32);

    foreach (var term in terms)
    {
        column.Item()
            .SectionLink(term.Name)
            .Text(term.Name)
            .FontColor(Colors.LightBlue.Darken2)
            .Underline();
    }

    foreach (var term in terms)
    {
        column.Item().PageBreak();

        column.Item().Section(term.Name).Text(text =>
        {
            text.Span(term.Name + "\n").FontSize(32);
            text.Span(term.Meaning);
        });
    }
});
