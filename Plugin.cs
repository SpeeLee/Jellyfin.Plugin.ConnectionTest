using System;
using System.Collections.Generic;
using Jellyfin.Plugin.ConnectionTest.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyfin.Plugin.ConnectionTest;

public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
        Instance = this;
    }

    public static Plugin? Instance { get; private set; }

    public override string Name => "Connection Test";

    public override Guid Id => Guid.Parse("6f1c2a9e-3b7d-4c58-9a41-5e0d8b2f7c13");

    public IEnumerable<PluginPageInfo> GetPages()
    {
        yield return new PluginPageInfo
        {
            Name = "connectiontest",
            EmbeddedResourcePath = GetType().Namespace + ".Web.connectiontest.html",
            EnableInMainMenu = true,
            DisplayName = "Connection Test"
        };
    }
}
