public class PageNumberComponent : IDynamicComponent
{
    public DynamicComponentComposeResult Compose(DynamicContext context)
    {
        var isOddPage = context.PageNumber % 2 == 1;

        var content = context.CreateElement(container =>
        {
            container
                .StyleIf(isOddPage, x => x.AlignRight())
                .Text($"Page {context.PageNumber}");
        });

        return new DynamicComponentComposeResult
        {
            Content = content,
            HasMoreContent = false
        };
    }
}
