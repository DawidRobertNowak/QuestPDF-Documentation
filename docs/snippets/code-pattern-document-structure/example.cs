public class MultiSectionReport
{
    public Document CreateDocument()
    {
        return Document.Create(document => document.Page(page =>
        {
            page.Size(PageSizes.A5);
            page.Margin(35);
            page.DefaultTextStyle(x => x.FontSize(16));

            page.Content().Column(column =>
            {
                column.Item().Compose(TitlePage);
                column.Item().PageBreak();
                column.Item().Compose(RedSection);
                column.Item().PageBreak();
                column.Item().Compose(GreenSection);
            });

            page.Footer().Compose(PageNumber);
        }));
    }

    private void TitlePage(IContainer container)
    {
        container
            .Extend()
            .AlignMiddle()
            .Text("Multi-section report")
            .AlignCenter()
            .FontSize(48)
            .Bold();
    }

    private void RedSection(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(15);

            column.Item()
                .Background(Colors.Red.Lighten3)
                .Padding(10)
                .Text("Red section")
                .FontSize(24)
                .Bold();

            column.Item().Text(Placeholders.LoremIpsum());

            column.Item().Inlined(inlined =>
            {
                inlined.Spacing(15);

                for (var i = 0; i < 6; i++)
                {
                    inlined.Item()
                        .Width(106)
                        .Height(75)
                        .Background(Colors.Red.Lighten3);
                }
            });
        });
    }

    private void GreenSection(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(15);

            column.Item()
                .Background(Colors.Green.Lighten3)
                .Padding(10)
                .Text("Green section")
                .FontSize(24)
                .Bold();

            column.Item().Text(Placeholders.LoremIpsum());

            column.Item().Inlined(inlined =>
            {
                inlined.Spacing(15);

                for (var i = 0; i < 12; i++)
                {
                    inlined.Item()
                        .Width(106)
                        .Height(75)
                        .Background(Colors.Green.Lighten3);
                }
            });
        });
    }

    private void PageNumber(IContainer container)
    {
        container.AlignCenter().Text(text => text.CurrentPageNumber());
    }
}
