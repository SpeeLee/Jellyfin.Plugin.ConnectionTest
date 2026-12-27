using System;
using System.Text.Json.Serialization;

namespace Jellyfin.Plugin.ConnectionTest;

public record StreamingRecommendation(
    [property: JsonPropertyName("measuredMbps")] double MeasuredMbps,
    [property: JsonPropertyName("bitrate")] int Bitrate,
    [property: JsonPropertyName("referenceHeight")] int ReferenceHeight);

public static class RecommendationEngine
{
    // Jellyfin Web 12.3 qualityOptions.js; the height is a client preset hint,
    // not an enforced resolution limit.
    private static readonly (int Bitrate, int Height)[] Presets =
    {
        (120_000_000, 2160),
        (80_000_000, 2160),
        (60_000_000, 2160),
        (40_000_000, 2160),
        (20_000_000, 2160),
        (15_000_000, 1440),
        (10_000_000, 1440),
        (8_000_000, 1080),
        (6_000_000, 1080),
        (4_000_000, 720),
        (3_000_000, 720),
        (1_500_000, 720),
        (720_000, 480),
        (420_000, 360),
    };

    public static StreamingRecommendation? Recommend(double measuredMbps, double safetyFactor)
    {
        if (!double.IsFinite(measuredMbps) || measuredMbps <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(measuredMbps), "Speed must be finite and positive.");
        }

        if (!double.IsFinite(safetyFactor) || safetyFactor <= 0 || safetyFactor > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(safetyFactor), "Safety factor must be finite, positive and no greater than 1.");
        }

        var budget = measuredMbps * safetyFactor * 1_000_000;
        foreach (var preset in Presets)
        {
            if (budget >= preset.Bitrate)
            {
                return new StreamingRecommendation(measuredMbps, preset.Bitrate, preset.Height);
            }
        }

        return null;
    }
}
