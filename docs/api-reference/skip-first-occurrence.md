---
outline: false
---


# Skip first occurrence

Hides its content on the first page where it would appear, and shows it on all following ones.
Use it for a part of a header or footer that is needed only on later pages.


## Example

Call `SkipFirstOccurrence` before the content that should be skipped at first. While hidden, it takes no space, and neither does any padding set after the method.

In the example below, each term is displayed in a [RepeatingHeader](/api-reference/repeating-header-footer) above its definition. Only "Abstraction" is split between pages, so the "(continued)" label appears just once.

<<< @/snippets/skip-first-occurrence/example.cs{37 cs fold}

<div class="sheets">

![The first page: three terms with definitions, without any labels.](/api-reference/skip-first-occurrence-0.webp){.example}
![The second page: the rest of the definition of 'Abstraction' with the label '(continued)', then 'Namespace' without it.](/api-reference/skip-first-occurrence-1.webp){.example}

</div>

::: warning
Content that is not repeated is never displayed, because its only occurrence is skipped.
:::

::: tip
Combine this method with [ShowOnlyFirstOccurrence](/api-reference/show-only-first-occurrence) to choose specific pages. The order of calls matters:

| Calls                                                | Displayed on              |
|------------------------------------------------------|---------------------------|
| `.SkipFirstOccurrence().ShowOnlyFirstOccurrence()`   | second page only          |
| `.SkipFirstOccurrence().SkipFirstOccurrence()`       | third and following pages |
| `.ShowOnlyFirstOccurrence().SkipFirstOccurrence()`   | no page                   |
:::

::: info Obsolete API in 2026.12
| Obsolete                | Use instead                       |
|-------------------------|-----------------------------------|
| `container.SkipOnce()`  | `container.SkipFirstOccurrence()` |
:::
