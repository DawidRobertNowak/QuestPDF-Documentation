# Text Style

The methods below apply to the `Text` element, a single span and the [default text style](/api-reference/default-text-style.md).


To reuse the same look, store it in a `TextStyle` and apply it with `Style`:

```csharp
var important = TextStyle.Default.Bold().FontColor(Colors.Red.Medium);

text.Span("Important").Style(important);
```

## Font Size

Font size measures the height of text characters, determining how large or small the text appears.

It's worth noting that different fonts may render text with different visual sizes, even when assigned the same numerical font size.

<<< @/snippets/text-style/font-size.cs{7,11,15}

![Three lines of text at font sizes 16, 24 and 36, each larger than the previous one.](/api-reference/text-font-size.webp){.example}


## Font Family

A font family is a collection of related fonts that share a consistent design style but may vary in weight, style, or width.

Examples of font families include Lato, Noto Serif and JetBrains Mono. Fonts other than the built-in Lato must be available to your application, see [font management](/api-reference/text/font-management.md).

<<< @/snippets/text-style/font-family.cs{10,14}

![Three lines of text written in Lato, Noto Serif and the monospaced JetBrains Mono.](/api-reference/text-font-family.webp){.example}


## Font Fallback

The Font Fallback option is a list of alternative fonts that are used when specific glyphs are unavailable in the primary font. This ensures that text is displayed correctly across different systems and environments.

A common example is the display of non-Latin characters, such as Arabic or Chinese, which may not be supported by all fonts.

<<< @/snippets/text-style/font-fallback.cs{3}

![An English sentence that ends with an Arabic word.](/api-reference/text-font-fallback.webp){.example}

It's also useful for displaying emojis, which are not universally supported by all fonts.

<<< @/snippets/text-style/font-fallback-emoji.cs{3}

![A sentence with five black and white emojis between the words.](/api-reference/text-font-fallback-emoji.webp){.example}

By default, an exception is thrown when no font on the list contains a given glyph.

::: tip
Rather than repeating the fallback list on every text element, configure it once in the [default text style](/api-reference/default-text-style.md) of the page or document.
Learn more in the [font management](/api-reference/text/font-management.md#covering-additional-languages) section.
:::


## Font Color

The font color determines the color applied to text characters, affecting their visual appearance.

It also influences the default color of text decorations, such as underlines.

<<< @/snippets/text-style/font-color.cs

![A sentence in which the words 'red', 'green' and 'blue' are written in these colors.](/api-reference/text-font-color.webp){.example}

<!--@include: ../tip-color.md-->


## Background Color

Sets a solid background color for the text.

This color fills the area behind the text, enhancing contrast and providing visual emphasis. To color a whole container, use [Background](/api-reference/background.md).

<<< @/snippets/text-style/background-color.cs{6}

![A sentence with a yellow background behind the word 'algorithm'.](/api-reference/text-font-background.webp){.example}


## Font Weight

Determines the thickness of the text characters, ranging from light to bold, to create visual hierarchy or emphasis.

Please note that not all fonts support every weight. If the specified weight isn't available, the library selects another one. For `SemiBold` and above, it prefers a heavier weight, even when a lighter one is closer.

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
QuestPDF does not currently support variable fonts, where a single file covers a range of weights. Use a separate file for each weight instead.
:::


## Italic

Renders text with an italic effect, where letters are slightly slanted to the right.

Commonly used for emphasis or to distinguish specific words.

<<< @/snippets/text-style/italic.cs{4}

![A sentence with the word 'important' in italics.](/api-reference/text-font-italic.webp){.example}


## Decorations

Applies decorative lines on text. Commonly used to emphasize specific words or phrases.

### Positions

The line can be placed below, through or above the text:

<<< @/snippets/text-style/decoration-types.cs

![The word 'underline' has a line below it, 'strikethrough' is crossed out, and 'overline' has a line above it.](/api-reference/text-decoration-types.webp){.example}

### Styles

It is also possible to customize the decoration line style:

<<< @/snippets/text-style/decoration-styles.cs

![Five underlined words, each with a different line: solid, double, wavy, dotted and dashed.](/api-reference/text-decoration-styles.webp){.example}

### Styling

By default, the decoration line color is the same as the text color, and the decoration thickness is determined by the font.
However, these properties can be customized.

`DecorationThickness` is a multiplier: 2 makes the line twice as thick as the default.

<<< @/snippets/text-style/decorations-advanced.cs{6-9}

![A sentence with a misspelled word marked with a red wavy underline.](/api-reference/text-decoration-advanced.webp){.example}

::: warning
Calling `DecorationColor` before `FontColor` has no effect: the line takes the color of the text.
:::


<div id="subscript"></div>
<div id="superscript"></div>

## Subscript and Superscript

Subscript displays text slightly below the baseline, and superscript above it. Both use a smaller font size.

Subscript is commonly used for chemical formulas or mathematical notations, while superscript suits exponents, footnotes and ordinal indicators.

<<< @/snippets/text-style/subscript-and-superscript.cs{4,6}

![The sentence '1 m3 of H2O weighs about 1000 kg.' The digit 3 is written as a superscript, and the digit 2 as a subscript.](/api-reference/text-subscript-and-superscript.webp){.example}


## Line Height

Adjusts the vertical spacing between lines of text, affecting readability and overall text layout.
The added space is proportional to the text size.

By default, the value comes from the font itself. For Lato, it is 1.2.

<<< @/snippets/text-style/line-height.cs{15}

![Three grey boxes with the same paragraph. The lines are close together in the first box and furthest apart in the last one.](/api-reference/text-line-height.webp){.example}


## Letter Spacing

Adjusts the horizontal spacing between characters in the text, affecting readability and overall visual style. Commonly increased in uppercase labels and reduced in large headings.

The value is proportional to the text size. For example, 0.1 adds 2 points at font size 20. A negative value brings the letters closer together.

<<< @/snippets/text-style/letter-spacing.cs{10,14}

![Three lines of text: default, wider and tighter spacing between letters.](/api-reference/text-letter-spacing.webp){.example}


## Word Spacing

Adjusts the horizontal spacing between words, while the gaps inside them stay the same. Helps separate words more clearly, for example in text with reduced [letter spacing](#letter-spacing).

The value is proportional to the text size. For example, 0.5 adds 10 points at font size 20. A negative value moves the words closer together.

<<< @/snippets/text-style/word-spacing.cs{10,14}

![Three lines of text: default, wider and tighter spacing between words.](/api-reference/text-word-spacing.webp){.example}


## Hyphenation

QuestPDF supports hyphenation by breaking words at soft hyphen characters `U+00AD` and rendering a hyphen at the break.

It does not hyphenate text automatically. Please use a dedicated hyphenation library to insert soft hyphens for you.

A soft hyphen is invisible and is rendered only when the line actually breaks at that position. This behavior is always enabled and requires no configuration.

<<< @/snippets/text-hyphenation/soft-hyphen.cs

![The same German sentence twice. In the first box, long words move to the next line. In the second, they are split with hyphens and the lines are filled more evenly.](/api-reference/text-hyphenation.webp){.example}


## Font Features

Font features are a set of typographic features that can be applied to text to enhance its appearance.
They are used to control various aspects of text rendering.

Font features are always encoded as 4-character long strings. For example, the ligatures feature is encoded as `liga`, while the kerning feature as `kern`.
For a list of available features, refer to the `QuestPDF.Helpers.FontFeatures` class.

To switch them on or off, use the `EnableFontFeature` and `DisableFontFeature` methods.

The example below uses the `StandardLigatures` font feature, which replaces specific pairs of letters (such as 'fi' or 'fl') with a single, combined glyph to enhance aesthetics.

<<< @/snippets/text-style/text-font-features.cs{12}

![The words 'fly and fight' twice. In the second line, the letters 'fl' and 'fi' are joined.](/api-reference/text-font-features.webp){.example}

::: info
QuestPDF disables the `StandardLigatures` feature by default. Enable it explicitly whenever you want ligatures in your document.
:::

::: tip
Please note that fonts usually support only a subset of font features.
If you try to enable a feature that is not supported by the font, it will be ignored.
Moreover, some fonts have features enabled by default, and you may not see any difference when enabling them.
:::


## Break Anywhere

Allows a line to break between any two characters, not only at word boundaries such as spaces or hyphens.

Use it when evenly filled lines matter more than readable breaks, e.g. hashes or identifiers in narrow columns. Without this setting, only words longer than the line are split.

<<< @/snippets/text-style/break-anywhere.cs{15}

![The same list of transaction identifiers twice. In the first box, each identifier stays whole and the lines have different lengths. In the second, identifiers are split and the lines are full.](/api-reference/text-break-anywhere.webp){.example}
