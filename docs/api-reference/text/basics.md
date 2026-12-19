---
outline: false
---


# Text

Draws text. Long content is wrapped into lines and continues on the next page when needed.


## Simple usage

In most cases, text content can be added using the following shorthand. It inherits the default style.

<<< @/snippets/text-basic/basic.cs

![The words 'Hello, World!' in black on a white background.](/api-reference/text-basic.webp){.example}


## Customization

The `Text` method returns a descriptor that allows further customization of the text style.

<<< @/snippets/text-basic/basic-with-style.cs{7-8,12-14,18-20}

![Three grey boxes: the first contains blue text, the second bold and underlined text, and the third small centered text.](/api-reference/text-basic-descriptor.webp){.example}


## Rich text formatting

It is also possible to format specific parts of the text content using spans:

<<< @/snippets/text-basic/rich.cs

![The sentence 'The chemical formula of sulfuric acid is H2SO4.' The words 'chemical formula' are underlined, 'sulfuric acid' has a yellow background, and the digits are written as subscripts.](/api-reference/text-rich.webp){.example}


## Multiple lines

| Method        | What it adds                                                       |
|---------------|--------------------------------------------------------------------|
| **Span**      | Text that stays on the current line, next to the previous content. |
| **Line**      | Text followed by a line break.                                     |
| **EmptyLine** | A line break only. Called after `Line`, it leaves a blank line.    |

<<< @/snippets/text-basic/lines.cs

![A delivery address with a bold heading and one piece of information per line, followed by a blank line and a short note for the courier.](/api-reference/text-lines.webp){.example}


## Typography pattern

The typography pattern helps maintain consistent text styling across your documents. First, describe the title, headline and paragraph in one class:

```csharp
public static class Typography
{
    public static TextStyle Title => TextStyle
        .Default
        .FontSize(28)
        .Bold();

    public static TextStyle Headline => TextStyle
        .Default
        .FontSize(20)
        .FontColor(Colors.LightBlue.Darken2);

    public static TextStyle Normal => TextStyle
        .Default
        .FontSize(16)
        .LineHeight(1.25f);
}
```

Then, apply them with the `Style` method:

<<< @/snippets/text-basic/typography-pattern.cs{7,11,15}

![A large bold title 'Annual report', a smaller blue headline 'Revenue' and a sentence in regular text.](/api-reference/text-typography.webp){.example}


## Hyperlinks

Hyperlink is a clickable text that redirects the user to a specific webpage.

```csharp
text.Hyperlink("QuestPDF website", "https://www.questpdf.com");
```

::: tip
Learn more about links in text and around other content in the [Hyperlinks](/api-reference/hyperlink.md) section.
:::
