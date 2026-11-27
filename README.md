# EBY VSEX — Android UI starter

A .NET MAUI Android settings-panel starter in a dark crimson theme.

## Requirements
- .NET 10 SDK with the .NET MAUI workload
- Android SDK
- Visual Studio 2022 with MAUI workload, or the .NET CLI

## Build
```bash
dotnet workload install maui-android
dotnet restore
dotnet build -f net10.0-android
```

To install/run on a connected Android device:
```bash
dotnet build -f net10.0-android -t:Run
```

## Scope
This starter is a local configuration UI. Its switches and preferences are for a visual demo/prototype only. It does not inspect another app, access game memory, inject code, or provide an ESP overlay in third-party multiplayer games.
