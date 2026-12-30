public class ChangeBarsComponent : IDynamicComponent
{
    public DynamicComponentComposeResult Compose(DynamicContext context)
    {
        var changes = context
            .GetContentCapturedPositions("change")
            .Where(x => x.PageNumber == context.PageNumber);

        var content = context.CreateElement(container => container.Layers(layers =>
        {
            layers.PrimaryLayer();

            foreach (var change in changes)
            {
                layers.Layer()
                    .Unconstrained()
                    .OffsetX(15)
                    .OffsetY(change.Y)
                    .Width(5)
                    .Height(change.Height)
                    .Background(Colors.LightBlue.Darken2);
            }
        }));

        return new DynamicComponentComposeResult
        {
            Content = content,
            HasMoreContent = false
        };
    }
}
