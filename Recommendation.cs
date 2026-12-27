using System;

namespace Jellyfin.Plugin.ConnectionTest;

public record StreamingRecommendation(double MeasuredMbps, int BitrateMbps, string Resolution, int Width, int Height);

public static class RecommendationEngine
{
    // Minimum budget (Mbps) required for each tier, highest first.
    private static readonly (int MinMbps, int MaxMbps, string Label, int W, int H)[] Tiers =
    {
        (40, 120, "4K", 3840, 2160),
        (8, 40, "1080p", 1920, 1080),
        (4, 8, "720p", 1280, 720),
        (2, 4, "480p", 854, 480),
    };

    public static StreamingRecommendation Recommend(double measuredMbps, double safetyFactor)
    {
        var budget = measuredMbps * safetyFactor;
        foreach (var t in Tiers)
        {
            if (budget >= t.MinMbps)
            {
                return new StreamingRecommendation(measuredMbps, (int)Math.Min(budget, t.MaxMbps), t.Label, t.W, t.H);
            }
        }

        return new StreamingRecommendation(measuredMbps, Math.Max(1, (int)budget), "360p", 640, 360);
    }
}
