container
    .Column(column =>
    {
        var terms = new[]
        {
            ("Repository",
                "A storage location for source code and "
                + "related files. It keeps the full history "
                + "of changes made to a project."),
            ("Version Control",
                "A system that tracks changes to code over "
                + "time. It helps developers work together "
                + "and return to previous versions."),
            ("Abstraction",
                "A concept that hides complex details and "
                + "exposes only the necessary parts. It lets "
                + "developers focus on the general design."),
            ("Namespace",
                "A container that groups related names, such "
                + "as classes. It prevents naming conflicts "
                + "in large projects.")
        };

        column.Spacing(50);

        foreach (var (term, definition) in terms)
        {
            column.Item()
                .RepeatingHeader(header => header.Row(row =>
                {
                    row.Spacing(10);

                    row.AutoItem().Text(term)
                        .FontSize(40).Bold();

                    row.AutoItem()
                        .SkipFirstOccurrence()
                        .Text("(continued)").FontSize(40)
                        .FontColor(Colors.LightBlue.Darken2);
                }))
                .Text(definition);
        }
    });
