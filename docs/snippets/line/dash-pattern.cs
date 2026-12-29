container.Width(200).Column(column =>
{
    column.Spacing(20);

    column.Item().LineHorizontal(5).LineDashPattern([4, 4]);
    column.Item().LineHorizontal(5).LineDashPattern([12, 12]);
    column.Item().LineHorizontal(5).LineDashPattern([4, 4, 12, 4]);
});
