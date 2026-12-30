container.Column(column =>
{
    column.Spacing(15);

    column.Item()
        .Text("Business details")
        .FontColor(Colors.LightBlue.Darken2)
        .FontSize(24)
        .Bold();

    AddContactItem("phone.svg", "+1 202 555 0100");
    AddContactItem("email.svg", "contact@example.com");
    AddContactItem("web.svg", "www.example.com");

    void AddContactItem(string icon, string label)
    {
        column.Item().Row(row =>
        {
            row.Spacing(15);
            row.FixedItem(32).Svg($"Resources/Icons/{icon}");
            row.FlexItem().AlignMiddle().Text(label);
        });
    }
});
