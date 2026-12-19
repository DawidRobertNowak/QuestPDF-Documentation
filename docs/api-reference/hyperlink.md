---
outline: false
---


# Hyperlink

Creates a clickable area that redirects the user to a webpage.


## Content

Hyperlink can span any content, including text, images or other elements.

<<< @/snippets/hyperlink/element-example.cs{10}

<div class="pdf-sample" style="aspect-ratio: 520 / 144.75">
<object data="/api-reference/hyperlink-element.pdf#toolbar=0&navpanes=0" type="application/pdf">

[![The text 'Click the logo to open the NuGet website.' with the NuGet logo below it.](/api-reference/hyperlink-element.webp){.example}](/api-reference/hyperlink-element.pdf)

</object>
</div>

::: tip
The clickable area covers all the available space, even when the content is smaller. To limit it, call `Width` or `AlignLeft` before `Hyperlink`.
:::


## Inside text

Hyperlinks can also be placed inside text elements. By default, they look like regular text, so give them a distinct style.

<<< @/snippets/hyperlink/inside-text-example.cs{5-7}

<div class="pdf-sample" style="aspect-ratio: 520 / 74">
<object data="/api-reference/hyperlink-text.pdf#toolbar=0&navpanes=0" type="application/pdf">

[![The sentence 'To learn more, visit the QuestPDF website.' The last two words are blue and underlined.](/api-reference/hyperlink-text.webp){.example}](/api-reference/hyperlink-text.pdf)

</object>
</div>


## Email and phone number

The address does not have to be a webpage. Use the `mailto:` prefix for an email and `tel:` for a phone number:

```csharp
text.Hyperlink("Send an email", "mailto:contact@example.com");
text.Hyperlink("Call us", "tel:+15550100100");
```
