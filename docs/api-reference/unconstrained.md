# Unconstrained

Removes size constraints and grants its content virtually unlimited space.
The element itself takes no space in the layout, so it does not push other content.
Its content can extend beyond its parent and overlap other elements.
To place the content exactly, combine it with [Offset](/api-reference/offset).


## Example

The "NEW" badge is the first item of the column. `Offset` moves it outside the card, over its top-left corner.
Without `Unconstrained`, the badge takes the full width of the column and its space stays reserved, so the text below starts lower.

<<< @/snippets/unconstrained/example.cs{7}

<div class="example-pair">
<div>

#### Without Unconstrained

![A grey card with the text 'QuestPDF 2026.12, Release notes'; a blue 'NEW' badge sticks out of its top-left corner, stretched to the width of the card, and the text starts lower.](/api-reference/unconstrained-without.webp){.example}

</div>
<div>

#### With Unconstrained

![The same card where the blue 'NEW' badge is only as wide as its text and the text starts at the top of the card.](/api-reference/unconstrained.webp){.example}

</div>
</div>
