---
outline: false
---


# Show only first occurrence

Shows its content only on the first page where it appears, and hides it on all following ones.
Use it for a part of a header or footer that should not be repeated.


## Example

Call `ShowOnlyFirstOccurrence` before the content that should appear only once. On the following pages, it takes no space, and neither does any padding set after the method.

In the example below, [RepeatingHeader](/api-reference/repeating-header-footer) displays the invoice number on both pages, but the payment details only on the first.

<<< @/snippets/show-only-first-occurrence/example.cs{10}

<div class="sheets">

![The first page: an invoice number with payment details below it, followed by products 1 to 11.](/api-reference/show-only-first-occurrence-0.webp){.example}
![The second page: only the invoice number, followed by products 12 to 20.](/api-reference/show-only-first-occurrence-1.webp){.example}

</div>

::: tip
To display different content on the following pages, use [SkipFirstOccurrence](/api-reference/skip-first-occurrence).
:::

::: info Obsolete API in 2026.12
| Obsolete                | Use instead                           |
|-------------------------|---------------------------------------|
| `container.ShowOnce()`  | `container.ShowOnlyFirstOccurrence()` |
:::
