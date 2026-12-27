# Jellyfin Connection Test

Experimental plugin for Jellyfin Server 12.3. It measures connection throughput
and recommends a streaming bitrate.

## Install

In the Jellyfin dashboard, add this plugin repository URL under Plugins >
Repositories:

```
https://raw.githubusercontent.com/SpeeLee/Jellyfin.Plugin.ConnectionTest/main/manifest.json
```

Find Connection Test in the plugin catalog, install it, and restart Jellyfin.

## Limitations

- This is an experimental build and has not been tested against a running server.
- The test page is a plugin configuration page in the administrator dashboard,
  not a general client menu. It is not available in other Jellyfin clients.
- Applying a bitrate requires administrator authorization and changes the
  current account's remote bitrate limit for all its clients, not just this device.
- Recommendations use the Jellyfin Web 12.3 video quality preset bitrates with
  30% headroom. The list is maintained locally because Jellyfin does not expose
  client quality presets through its server API. Other clients or versions may
  offer different options, and options may depend on the video being played.
- The displayed reference height comes from the web client's preset metadata;
  it does not enforce or guarantee a resolution. Actual resolution depends on
  the video, client and transcoding.
- A test over Tailscale on the same Wi-Fi measures that local path, not the
  speed of a future connection from outside the network.

The preset values are based on
[Jellyfin Web 12.3 quality options](https://github.com/jellyfin/jellyfin-web/blob/v12.3/src/components/qualityOptions.js).

## Build

Use the .NET 10 SDK:

```
dotnet build -c Release
```
