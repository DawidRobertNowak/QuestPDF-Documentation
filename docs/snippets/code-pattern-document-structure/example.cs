public class AnnualReport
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
                column.Item().Compose(Summary);
                column.Item().PageBreak();
                column.Item().Compose(Details);
            });

            page.Footer().Compose(PageNumber);
        }));
    }

    private void TitlePage(IContainer container)
    {
        container
            .Extend()
            .AlignMiddle()
            .Text("Annual report")
            .AlignCenter()
            .FontColor(Colors.LightBlue.Darken2)
            .FontSize(48)
            .Bold();
    }

    private void Summary(IContainer container)
    {
        container
            .Background(Colors.LightBlue.Lighten4)
            .Padding(20)
            .Column(column =>
            {
                column.Spacing(10);
                column.Item().Text("Summary").FontSize(24).Bold();
                column.Item().Text(Placeholders.LoremIpsum());
            });
    }

    private void Details(IContainer container)
    {
        string[] quarters = ["Winter", "Spring", "Summer", "Autumn"];

        container.Column(column =>
        {
            column.Spacing(10);
            column.Item().Text("Details").FontSize(24).Bold();

            foreach (var quarter in quarters)
            {
                column.Item().Text(quarter).FontSize(20);
                column.Item().Text(Placeholders.LoremIpsum());
            }
        });
    }

    private void PageNumber(IContainer container)
    {
        container.AlignCenter().Text(text => text.CurrentPageNumber());
    }
}
