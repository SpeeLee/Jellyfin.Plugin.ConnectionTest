using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.ConnectionTest.Configuration;

public class PluginConfiguration : BasePluginConfiguration
{
    /// <summary>Fraction of measured throughput used as the streaming budget (headroom for jitter).</summary>
    public double SafetyFactor { get; set; } = 0.7;

    /// <summary>Maximum size in MB of a single test transfer.</summary>
    public int MaxTestMegabytes { get; set; } = 50;
}
