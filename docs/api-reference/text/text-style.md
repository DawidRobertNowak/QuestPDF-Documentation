# Text Style

The methods below work on a whole `Text` element, a single span and the [default style](/api-reference/default-text-style.md).


To reuse the same look, store it in a `TextStyle` object:

```csharp
var important = TextStyle.Default.Bold().FontColor(Colors.Red.Medium);

text.Span("Important").Style(important);
```

## Font Size

Measures the height of characters, determining how large or small the text appears.

It's worth noting that fonts may differ in visual size, even when assigned the same numerical value.

<<< @/snippets/text-style/font-size.cs{7,11,15}

![Three lines of text at font sizes 16, 24 and 36, each larger than the previous one.](/api-reference/text-font-size.webp){.example}


## Font Family

A font family is a collection of related typefaces that share a consistent design but may vary in weight, slant or width.

Examples include Noto Serif, JetBrains Mono and Lato, which is built into the library. Any other family must be available to your application, see [font management](/api-reference/text/font-management.md).

<<< @/snippets/text-style/font-family.cs{10,14}

![Three lines of text written in Lato, Noto Serif and the monospaced JetBrains Mono.](/api-reference/text-font-family.webp){.example}


## Font Fallback

Defines a list of alternative families, used when the primary font does not contain a specific glyph. This ensures that text is displayed correctly across different systems and environments.

A common example is non-Latin characters, such as Arabic or Chinese, which many fonts do not support.

<<< @/snippets/text-style/font-fallback.cs{3}

![An English sentence that ends with an Arabic word.](/api-reference/text-font-fallback.webp){.example}

It's also useful for emojis:

<<< @/snippets/text-style/font-fallback-emoji.cs{3}

![A sentence with five black and white emojis between the words.](/api-reference/text-font-fallback-emoji.webp){.example}

By default, an exception is thrown when no font on the list contains a given glyph.

::: tip
Rather than repeating the list on every element, configure it once in the [default text style](/api-reference/default-text-style.md) of the page or document.
Learn more in the [font management](/api-reference/text/font-management.md#covering-additional-languages) section.
:::


## Font Color

Determines the color of the characters.

Decorations, such as underlines, also use it by default.

<<< @/snippets/text-style/font-color.cs

![A sentence in which the words 'red', 'green' and 'blue' are written in these colors.](/api-reference/text-font-color.webp){.example}

<!--@include: ../tip-color.md-->


## Background Color

Fills the area behind the text with a solid color. To cover a whole container, use [Background](/api-reference/background.md).

<<< @/snippets/text-style/background-color.cs{6}

![A sentence with a yellow background behind the word 'algorithm'.](/api-reference/text-font-background.webp){.example}


## Font Weight

Determines the thickness of the text characters, ranging from light to bold.

Please note that not all fonts support every weight. If the specified one isn't available, the library selects another. For `SemiBold` and above, it prefers heavier variants, even when a lighter one is closer.

| Name          | CSS Value | Example Text                                   |
|---------------|-----------|------------------------------------------------|
| Thin          | 100       | <span style="font-weight: 100">Example</span>  |
| ExtraLight    | 200       | <span style="font-weight: 200">Example</span>  |
| Light         | 300       | <span style="font-weight: 300">Example</span>  |
| NormalWeight  | 400       | <span style="font-weight: 400">Example</span>  |
| Medium        | 500       | <span style="font-weight: 500">Example</span>  |
| SemiBold      | 600       | <span style="font-weight: 600">Example</span>  |
| Bold          | 700       | <span style="font-weight: 700">Example</span>  |
| ExtraBold     | 800       | <span style="font-weight: 800">Example</span>  |
| Black         | 900       | <span style="font-weight: 900">Example</span>  |
| ExtraBlack    | 1000      | <span style="font-weight: 1000">Example</span> |

<<< @/snippets/text-style/font-weight.cs

![A sentence in which the words 'bold', 'normal', 'light' and 'thin' are written with these weights.](/api-reference/text-font-weight.webp){.example}

::: warning
QuestPDF does not currently support variable fonts, which cover a range of weights with a single file. Deploy a separate one for each variant instead.
:::


## Italic

Renders text with an italic effect, where letters are slightly slanted to the right.

<<< @/snippets/text-style/italic.cs{4}

![A sentence with the word 'important' in italics.](/api-reference/text-font-italic.webp){.example}


## Decorations

Applies decorative lines on text.

### Positions

The line can be placed below, through or above the text:

<<< @/snippets/text-style/decoration-types.cs

![The word 'underline' has a line below it, 'strikethrough' is crossed out, and 'overline' has a line above it.](/api-reference/text-decoration-types.webp){.example}

### Styles

It is also possible to customize the decoration line style:

<<< @/snippets/text-style/decoration-styles.cs

![Five underlined words, each with a different line: solid, double, wavy, dotted and dashed.](/api-reference/text-decoration-styles.webp){.example}

### Styling

By default, the line has the color of the text, and the font determines how thick it is.
However, both properties can be customized.

`DecorationThickness` is a multiplier: 2 doubles the default value.

<<< @/snippets/text-style/decorations-advanced.cs{6-9}

![A sentence with a misspelled word marked with a red wavy underline.](/api-reference/text-decoration-advanced.webp){.example}

::: warning
`DecorationColor` has no effect when followed by `FontColor`.
:::


<div id="subscript"></div>
<div id="superscript"></div>

## Subscript and Superscript

Subscript displays text slightly below the baseline, and superscript above it. Both use a smaller font size.

<<< @/snippets/text-style/subscript-and-superscript.cs{4,6}

![The sentence '1 m3 of H2O weighs about 1000 kg.' The digit 3 is written as a superscript, and the digit 2 as a subscript.](/api-reference/text-subscript-and-superscript.webp){.example}


## Line Height

Adjusts the vertical spacing between lines.
The gap is proportional to the text size.

By default, the value comes from the font itself. For Lato, it is 1.2.

<<< @/snippets/text-style/line-height.cs{15}

![Three grey boxes with the same paragraph. The lines are close together in the first box and furthest apart in the last one.](/api-reference/text-line-height.webp){.example}


## Letter Spacing

Adjusts the horizontal spacing between characters. Commonly increased in uppercase labels and reduced in large headings.

The value is proportional to the font size: at 20 points, 0.1 adds 2. Use a negative number to bring the letters closer together.

<<< @/snippets/text-style/letter-spacing.cs{10,14}

![Three lines of text: default, wider and tighter spacing between letters.](/api-reference/text-letter-spacing.webp){.example}


## Word Spacing

Adjusts the horizontal gaps between words, but not inside them. This improves legibility, for example in text with reduced [letter spacing](#letter-spacing).

The value is proportional to the font size: at 20 points, 0.5 adds 10. Use a negative number to move the words closer together.

<<< @/snippets/text-style/word-spacing.cs{10,14}

![Three lines of text: default, wider and tighter spacing between words.](/api-reference/text-word-spacing.webp){.example}


## Hyphenation

QuestPDF can split words at the `U+00AD` character, called a soft hyphen. It is invisible unless the line breaks at that position. This behavior is always enabled and requires no configuration.

The library does not insert these characters automatically. Please use a dedicated hyphenation tool for that purpose.

<<< @/snippets/text-hyphenation/soft-hyphen.cs

![The same German sentence twice. In the first box, long words move to the next line. In the second, they are split with hyphens and the lines are filled more evenly.](/api-reference/text-hyphenation.webp){.example}


## Font Features

Font features are typographic options that enhance the appearance of text.

Each one is encoded as a 4-character string, for example `liga` for ligatures. The available names are listed in the `QuestPDF.Helpers.FontFeatures` class.

To switch them on or off, use the `EnableFontFeature` and `DisableFontFeature` methods.

The example below uses `StandardLigatures`, which replaces specific pairs of letters (such as 'fi' or 'fl') with a single, combined glyph.

<<< @/snippets/text-style/text-font-features.cs{12}

![The words 'fly and fight' twice. In the second line, the letters 'fl' and 'fi' are joined.](/api-reference/text-font-features.webp){.example}

::: info
QuestPDF disables `StandardLigatures` by default. To use them, enable this feature explicitly.
:::

::: tip
Please note that fonts usually support only a subset of features, and the others are ignored.
Some may already be active by default, so switching them on makes no visible difference.
:::


## Break Anywhere

Allows a line to break between any two characters, not only at word boundaries such as spaces or hyphens.

Use it when evenly filled lines matter more than readable breaks, e.g. hashes or identifiers in narrow columns. Without this setting, only words longer than the line are split.

<<< @/snippets/text-style/break-anywhere.cs{15}

![The same list of transaction identifiers twice. In the first box, each identifier stays whole and the lines have different lengths. In the second, identifiers are split and the lines are full.](/api-reference/text-break-anywhere.webp){.example}
