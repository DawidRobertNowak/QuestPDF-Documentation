page.Header().Dynamic(new ProgressBarComponent());

page.Content().Column(column =>
{
    foreach (var step in Enumerable.Range(1, 4))
    {
        if (step > 1)
            column.Item().PageBreak();

        column.Item().Extend().AlignCenter().AlignMiddle().Text($"Step {step}");
    }
});

page.Footer().Dynamic(new PageNumberComponent());
