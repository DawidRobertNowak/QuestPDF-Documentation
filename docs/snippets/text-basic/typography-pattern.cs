container.Column(column =>
{
    column.Spacing(10);

    column.Item()
        .Text("Annual report")
        .Style(Typography.Title);

    column.Item()
        .Text("Revenue")
        .Style(Typography.Headline);

    column.Item()
        .Text("Online orders grew faster than in-store sales.")
        .Style(Typography.Normal);
});
