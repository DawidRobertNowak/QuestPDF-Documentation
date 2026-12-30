var section = new SectionComponent();

section.Text("Invoice", "12/2026");
section.Custom("Status").Text("Paid").FontColor(Colors.Green.Darken2).Bold();
section.Custom("Seller").Component(new AddressComponent(seller));
section.Custom("Customer").Component(new AddressComponent(customer));

container.Component(section);
