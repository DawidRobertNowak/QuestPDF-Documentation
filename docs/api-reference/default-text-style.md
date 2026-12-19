---
outline: false
---

# Default text style

The `DefaultTextStyle` API allows you to define text styles that are automatically inherited by all child elements unless explicitly overridden.

This hierarchical approach simplifies style management, ensuring consistency across document sections while enabling easy local customizations.


## Style inheritance

A default style can be set at three levels:

| Method                       | Applies to                                           |
|------------------------------|------------------------------------------------------|
| `page.DefaultTextStyle`      | All text on the page, including the header and footer |
| `container.DefaultTextStyle` | All text inside the container                        |
| `text.DefaultTextStyle`      | All spans of a single `Text` element                 |

Styles from all levels are combined. When several of them set the same property, the closest one wins. Methods called directly on a text or span always take priority.

In the example below, each level adds one property: the page sets the font size, the container the color and the text the weight.

<<< @/snippets/default-text-style/inheritance.cs{5,10,17}

![Three lines of large text: black, blue, then blue and bold with the last word underlined.](/api-reference/default-text-style.webp){.example}

Instead of a lambda expression, you can also pass a `TextStyle` object, such as `TextStyle.Default.FontSize(20)`.

::: warning
Calling `DefaultTextStyle` again on the same `page` or `text` replaces the previous style instead of extending it.
:::


## Overriding inherited styles

To turn off an inherited decoration or italic, pass `false` to its method. To remove bold, use `NormalWeight`.

<<< @/snippets/default-text-style/override.cs{12,16}

![Three lines of text: bold and underlined, bold only, underlined only.](/api-reference/default-text-style-override.webp){.example}

::: warning
`TextStyle.Default` is an empty style. Applying it does not reset inherited settings.
:::
