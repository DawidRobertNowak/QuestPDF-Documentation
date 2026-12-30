container.Inlined(inlined =>
{
    inlined.Spacing(5);

    foreach (var i in Enumerable.Range(0, 20))
    {
        inlined.Item()
            .Width(50)
            .Height(50)
            .Background(Placeholders.BackgroundColor());
    }
});
