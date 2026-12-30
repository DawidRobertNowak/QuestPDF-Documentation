---
outline: false
---

# Placeholder content

Placeholders in QuestPDF let you quickly generate random text, numbers, colors, and images.
They are useful for prototyping document layouts or creating test data when real information is not yet available.

To mark an unfinished part of the layout, use the [Placeholder](/api-reference/placeholder.md) element.


## Text

Each method returns a new random value every time. The only exception is `LoremIpsum`, which always gives the same text.

| Method                       | Example result                          |
|------------------------------|-----------------------------------------|
| `Placeholders.LoremIpsum()`  | Lorem ipsum dolor sit amet, ...         |
| `Placeholders.Label()`       | Orientem omnes                          |
| `Placeholders.Sentence()`    | Etiam sententia red relevare vallis.    |
| `Placeholders.Question()`    | Rotam optimum magna cum?                |
| `Placeholders.Paragraph()`   | 3 to 5 sentences                        |
| `Placeholders.Paragraphs()`  | 2 to 4 paragraphs                       |
| `Placeholders.Name()`        | Sententia Discipulo                     |
| `Placeholders.Email()`       | naturalis83@comprehendo.com             |
| `Placeholders.PhoneNumber()` | 450-530-1787                            |
| `Placeholders.WebpageUrl()`  | www.mirantique.com                      |
| `Placeholders.Time()`        | 9:58:55 PM                              |
| `Placeholders.ShortDate()`   | 3/18/2026                               |
| `Placeholders.LongDate()`    | Friday, January 23, 2026                |
| `Placeholders.DateTime()`    | 6/11/2026 9:11:57 PM                    |
| `Placeholders.Integer()`     | 4011                                    |
| `Placeholders.Decimal()`     | 31.87                                   |
| `Placeholders.Percent()`     | 25%                                     |
| `Placeholders.Price()`       | $14.99                                  |

Dates, decimals and prices follow the regional settings of the application.

<<< @/snippets/placeholder-content/text.cs

![Four lines with a random name, email address, phone number and website.](/patterns-and-practices/placeholders-text.webp){.example}


## Colors

Both methods return a random color from the `Colors` class. See [Colors](/concepts/colors.md) for the whole palette.


<div id="backgroundcolor-example"></div>

`BackgroundColor` returns light colors, which keep the content on top of them readable:

<<< @/snippets/placeholder-content/background-color.cs{10}

![Twenty squares in random light colors.](/patterns-and-practices/placeholders-color-background.webp){.example}


<div id="color-example"></div>

`Color` returns more intense colors:

<<< @/snippets/placeholder-content/color.cs{9}

![Five short texts in random intense colors.](/patterns-and-practices/placeholders-color.webp){.example}


## Image

The `Placeholders.Image` method generates a soft color gradient, so you can test image placement, sizing, and alignment before real images become available. It can be used in two ways:

<<< @/snippets/placeholder-content/image.cs{6,9}

![Two gradients one below another: the upper is twice as wide as high, and the lower fills a higher area.](/patterns-and-practices/placeholders-image.webp){.example}

The numbers set only the proportions, because the generated image has no more than 64 pixels on the longer side.

To choose the proportions of an image that fills the available space, use the `AspectRatio` method. See [Aspect ratio](/api-reference/aspect-ratio.md) for examples.
