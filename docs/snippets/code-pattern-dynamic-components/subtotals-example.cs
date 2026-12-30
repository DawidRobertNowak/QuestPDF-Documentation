var items = Enumerable
    .Range(1, 16)
    .Select(i => new OrderItem($"Product {i}", Price: 10))
    .ToList();

page.Content().Dynamic(new SubtotalTableComponent(items));
