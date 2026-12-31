ICollection<string> svgPages = document.GenerateSvg();

var pageNumber = 1;

foreach (var svgPage in svgPages)
{
    File.WriteAllText($"page{pageNumber}.svg", svgPage);
    pageNumber++;
}
