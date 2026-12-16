---
outline: false
---


# Decoration

The `Decoration` element is obsolete in 2026.12.
Use the `RepeatingHeader` and `RepeatingFooter` methods instead: the `Before` section becomes the header, the `After` section becomes the footer, and the chain continues with the main content.

See [Repeating header and footer](/api-reference/repeating-header-footer) for the description and an example.


::: info Obsolete API in 2026.12
| Obsolete                                                                                                                                                       | Use instead                                                                                                       |
|----------------------------------------------------------------------------------------------------------------------------------------------------------------|-------------------------------------------------------------------------------------------------------------------|
| `container.Decoration(decoration => { decoration.Before().Text("Header"); decoration.Content().Text("Content"); decoration.After().Text("Footer"); })` | `container.RepeatingHeader(header => header.Text("Header")).RepeatingFooter(footer => footer.Text("Footer")).Text("Content")` |
:::
