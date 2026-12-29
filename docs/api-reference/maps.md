---
outline: false
---

# Maps

QuestPDF can display maps from any service that returns them as images. The example below uses the [Mapbox Static Images API](https://docs.mapbox.com/api/maps/static-images/), a paid service with a [free tier](https://www.mapbox.com/pricing).

<div id="example"></div>

## Download the map

::: warning
You need your own access token. [Generate it](https://console.mapbox.com/account/access-tokens/) in your Mapbox account and save it in the `MAPBOX_ACCESS_TOKEN` environment variable, not in the code.
:::

Add this class to your project:

```csharp{15-16}
static class MapboxClient
{
    private const string BaseUrl =
        "https://api.mapbox.com/styles/v1/mapbox/streets-v12/static";

    private static readonly HttpClient HttpClient = new();

    public static Task<byte[]> FetchMapAsync(
        double longitude,
        double latitude,
        double zoom,
        int width,
        int height)
    {
        var token = Environment
            .GetEnvironmentVariable("MAPBOX_ACCESS_TOKEN");

        // decimal numbers need a dot in every system language
        var position = FormattableString.Invariant(
            $"{longitude},{latitude},{zoom}");
        var size = $"{width}x{height}@2x";

        return HttpClient.GetByteArrayAsync(
            $"{BaseUrl}/{position}/{size}?access_token={token}");
    }
}
```

Width and height can be up to 1280 each. The `@2x` suffix doubles the number of pixels, so the map is sharper.

An invalid token or a connection problem causes an `HttpRequestException`.


## Add it to the document

Download the map first, then create the document. The layout code cannot wait for a response from the server.

```csharp{1-6,22}
var map = await MapboxClient.FetchMapAsync(
    longitude: 19.9376,
    latitude: 50.0616,
    zoom: 10,
    width: 500,
    height: 400);

Document
    .Create(document => document.Page(page =>
    {
        page.ContinuousSize(550);
        page.Margin(25);

        page.Content().Column(column =>
        {
            column.Item().Text("Map of Kraków").FontSize(20).Bold();
            column.Item()
                .Text("Capital of Lesser Poland Voivodeship")
                .FontSize(16)
                .Light();

            column.Item().PaddingTop(15).Image(map);
        });
    }))
    .GeneratePdf("map.pdf");
```

![A document with the heading 'Map of Kraków' and a map of the city with its surroundings; the Mapbox logo and the copyright notice are at the bottom of the map.](/api-reference/map.webp){.example}

::: warning
Keep the Mapbox logo and the "© Mapbox © OpenStreetMap" notice visible. See [Attribution](https://docs.mapbox.com/help/dive-deeper/attribution/) for the rules on printed maps.
:::
