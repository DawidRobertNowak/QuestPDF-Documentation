var seller = new Address("Seller Company", "12 Factory Street", "London");
var customer = new Address("Customer Company", "8 Park Avenue", "Oxford");

container.Row(row =>
{
    row.FlexItem().Component(new AddressComponent(seller));
    row.FlexItem().Component(new AddressComponent(customer));
});
