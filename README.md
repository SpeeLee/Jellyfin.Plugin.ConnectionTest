# Jellyfin Connection Test

Experimental plugin for Jellyfin Server 12.3. It measures connection throughput
and recommends a streaming bitrate and resolution.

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
- Resolution is a recommendation; it is not applied automatically.

## Build

Use the .NET 10 SDK:

```
dotnet build -c Release
```
