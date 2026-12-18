container
    .Row(row =>
    {
        row.Spacing(25);

        row.AutoItem()
            .Width(200)
            .Height(80)
            .Border(1, Colors.LightBlue.Darken3)
            .Padding(10)
            .ScaleToFit()
            .Text("Wireless headphones");

        row.AutoItem()
            .Width(200)
            .Height(80)
            .Border(1, Colors.LightBlue.Darken3)
            .Padding(10)
            .ScaleToFit()
            .Text("Wireless noise-cancelling headphones with a charging case and a spare cable");
    });
