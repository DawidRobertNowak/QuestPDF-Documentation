---
outline: false
---


# Show if

Displays its content only when a condition is true, without breaking the fluent API chain.
Use it for optional parts of a document.


## Example

Call `ShowIf` before the optional content. When the condition is false, everything placed after the method is hidden and takes no space.

In the example below, the "On sale" label is displayed only next to selected products.

<<< @/snippets/show-if/example.cs{19}

![A list of four products. The label 'On sale' is displayed next to the laptop and the monitor, but not next to the keyboard and the headphones.](/api-reference/show-if.webp){.example}

::: warning
Code placed after `ShowIf` is executed even when the condition is false. For example, `.ShowIf(image != null).Image(image)` throws an exception when the image is missing.
:::


## Page number

The condition can also depend on the current page number. This is useful in headers and footers, which repeat on every page.

In the example below, the header is displayed only on even pages:

```csharp
page.Header()
    .ShowIf(context => context.PageNumber % 2 == 0)
    .Text("Even page");
```
