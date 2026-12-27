using System;
using System.Text.Json;
using Jellyfin.Plugin.ConnectionTest;

static void Expect(double speed, double safety, int? bitrate, int? height)
{
    var actual = RecommendationEngine.Recommend(speed, safety);
    if (actual?.Bitrate != bitrate || actual?.ReferenceHeight != height)
    {
        throw new Exception($"Unexpected recommendation for {speed} Mbps: {actual}");
    }
}

Expect(135, 0.7, 80_000_000, 2160);
foreach (var (bitrate, height) in new (int, int)[]
{
    (120_000_000, 2160), (80_000_000, 2160), (60_000_000, 2160),
    (40_000_000, 2160), (20_000_000, 2160), (15_000_000, 1440),
    (10_000_000, 1440), (8_000_000, 1080), (6_000_000, 1080),
    (4_000_000, 720), (3_000_000, 720), (1_500_000, 720),
    (720_000, 480), (420_000, 360)
})
{
    Expect(bitrate / 1_000_000d, 1, bitrate, height);
}

Expect(79.99, 1, 60_000_000, 2160);
Expect(0.419, 1, null, null);

foreach (var speed in new[] { 0d, -1d, double.NaN, double.PositiveInfinity })
{
    try
    {
        RecommendationEngine.Recommend(speed, 0.7);
        throw new Exception($"Invalid speed {speed} was accepted.");
    }
    catch (ArgumentOutOfRangeException)
    {
    }
}

var json = JsonSerializer.Serialize(RecommendationEngine.Recommend(135, 0.7));
using var document = JsonDocument.Parse(json);
if (document.RootElement.GetProperty("bitrate").GetInt32() != 80_000_000 ||
    document.RootElement.GetProperty("referenceHeight").GetInt32() != 2160)
{
    throw new Exception("Recommendation JSON does not match the web page contract.");
}

Console.WriteLine("Recommendation tests passed.");
