---
outline: false
---


# Ensure space

Ensures that the content occupies at least a specified minimum height on the first page where it appears.
If less would fit, everything moves to the next page.
Use it for long elements that may be split, such as tables or lists.


## Example

Call `EnsureSpace` before any element and pass the minimum height in points; the default is 150.
Unlike [KeepTogether](/api-reference/keep-together), it allows a split when the first part is tall enough.

In the example below, only two products would fit under the text.
Together they are shorter than the required minimum, so the whole list starts on the second page.

<<< @/snippets/ensure-space/example.cs{10}

#### Without EnsureSpace

<div class="sheets">

![The first page: Chapter 1 with its text, and only two items of the product list at the bottom.](/api-reference/ensure-space-without-0.webp){.example}
![The second page: the remaining eight items of the list.](/api-reference/ensure-space-without-1.webp){.example}

</div>

#### With EnsureSpace

<div class="sheets">

![The first page: Chapter 1 with its text, and empty space at the bottom.](/api-reference/ensure-space-0.webp){.example}
![The second page: the whole list of ten products.](/api-reference/ensure-space-1.webp){.example}

</div>
