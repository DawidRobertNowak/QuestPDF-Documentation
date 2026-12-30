---
outline: false
---

# Components

Components in QuestPDF provide a powerful abstraction mechanism for creating reusable content across multiple document types.

By encapsulating specific content generation logic in standalone classes, you can significantly improve the modularity and maintainability of your PDF generation codebase.


<div id="example-address-component"></div>

## Example

A component is a class that implements the `IComponent` interface. Its `Compose` method describes the content, and the constructor takes the data:

<<< @/snippets/code-pattern-components/address-component.cs{3,5}

To place it in the document, pass an instance to the `Component` method. In the example below, the same component shows two different addresses:

<<< @/snippets/code-pattern-components/address-example.cs{6,7}

![Two addresses next to each other, each with the company name in bold, the street and the city.](/patterns-and-practices/code-pattern-component-address.webp){.example}

For a small fragment that needs little data, an [extension method](/concepts/code-patterns/extension-methods.md) is enough.


<div id="complex-example"></div>

## Configurable component

A component can also have its own methods that collect content before it is placed in the document. In the example below, `SectionComponent` keeps a list of labeled fields, and each of them can hold any content:

<<< @/snippets/code-pattern-components/section-component.cs{12,34}

`EmptyContainer.Create` prepares a container that has no place in the document yet. The `Element` method puts it there later.

Adding a field then takes one line. The last two contain the component from the previous example:

<<< @/snippets/code-pattern-components/section-example.cs{3,4,5,6}

![A section with four labeled fields: the invoice number, the status Paid in green, and the addresses of the seller and the customer.](/patterns-and-practices/code-pattern-component-configurable.webp){.example}

::: warning
Create a new `SectionComponent` for each place in the document. When the same instance is used twice, the second section has empty fields and no exception is thrown.
:::
