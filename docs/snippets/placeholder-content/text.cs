container.Column(column =>
{
    column.Spacing(10);

    column.Item().Text($"Name: {Placeholders.Name()}");
    column.Item().Text($"Email: {Placeholders.Email()}");
    column.Item().Text($"Phone: {Placeholders.PhoneNumber()}");
    column.Item().Text($"Website: {Placeholders.WebpageUrl()}");
});
