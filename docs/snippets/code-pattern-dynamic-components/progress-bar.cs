public class ProgressBarComponent : IDynamicComponent
{
    public DynamicComponentComposeResult Compose(DynamicContext context)
    {
        var progress = (float)context.PageNumber / context.TotalPages;

        var content = context.CreateElement(container =>
        {
            container
                .Background(Colors.LightBlue.Lighten4)
                .Height(8)
                .Width(context.AvailableSize.Width * progress)
                .Background(Colors.LightBlue.Darken2);
        });

        return new DynamicComponentComposeResult
        {
            Content = content,
            HasMoreContent = false
        };
    }
}
