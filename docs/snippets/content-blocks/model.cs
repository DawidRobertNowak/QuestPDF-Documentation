public abstract record ContentBlock;
public record HeadingBlock(string Text) : ContentBlock;
public record ParagraphBlock(string Text) : ContentBlock;
public record QuoteBlock(string Text) : ContentBlock;
