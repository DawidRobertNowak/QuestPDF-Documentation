var blocks = new List<ContentBlock>
{
    new HeadingBlock("Content blocks"),
    new ParagraphBlock(
        "This document was created from a list. " +
        "The type of each block decides how it looks."),
    new QuoteBlock("A quote is written in italics, with a line on the left."),
    new HeadingBlock("Any order"),
    new ParagraphBlock(
        "Blocks can be added, removed and moved " +
        "without any changes in the layout code.")
};
