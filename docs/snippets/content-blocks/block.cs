void Block(IContainer container, ContentBlock block)
{
    switch (block)
    {
        case HeadingBlock heading:
            container.Text(heading.Text).FontSize(28).Bold();
            break;

        case ParagraphBlock paragraph:
            container.Text(paragraph.Text);
            break;

        case QuoteBlock quote:
            container
                .BorderLeft(4)
                .BorderColor(Colors.LightBlue.Darken2)
                .PaddingLeft(15)
                .Text(quote.Text)
                .Italic();
            break;

        default:
            throw new NotSupportedException(block.GetType().Name);
    }
}
