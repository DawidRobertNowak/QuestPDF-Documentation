public record Address(string Company, string Street, string City);

public class AddressComponent(Address address) : IComponent
{
    public void Compose(IContainer container)
    {
        container.Column(column =>
        {
            column.Item().Text(address.Company).Bold();
            column.Item().Text(address.Street);
            column.Item().Text(address.City);
        });
    }
}
