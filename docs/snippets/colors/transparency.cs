container.Layers(layers =>
{
    layers.PrimaryLayer().Image("Resources/landscape.jpg");

    layers.Layer()
        .AlignBottom()
        .Background(Colors.Black.WithOpacity(0.5f))
        .Padding(15)
        .Text("Caption on a half-transparent background")
        .FontColor(Colors.White);
});
