# DS Tweaks Free Version (Native)

A free, open-source Windows optimization utility built with **C# / WPF / .NET 10**.

It runs as administrator, uses a compact dark purple interface, and keeps a backup of everything it changes.

## Features

- Home screen with live CPU, RAM and ping stats
- System, Gaming, Network, Game Optimizer, Utilities and Settings
- 16 reversible tweaks
- One-click **Optimize Now**
- Cloudflare DNS (1.1.1.1) with per-adapter backup
- Game Optimizer: high CPU priority and high GPU preference for running games
- Per-value backup and **Revert all**
- No key, login, license server or telemetry

## Build

Requires .NET 10 SDK.

```powershell
dotnet build -c Release
```

Publish the self-contained single-file exe:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true `
  -p:EnableCompressionInSingleFile=true `
  -o publish
```

## Installer

Requires Inno Setup 6.

```powershell
& "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" installer\setup.iss
```

Output: `dist\installer\DS-Tweaks-Setup-1.0.0.exe`

## Data

Settings and backups live in:

`%LOCALAPPDATA%\DSTweaks`

Uninstalling does not delete that folder.

## Links

- Discord: https://discord.gg/dstweaks
- Store: https://ds-tweaks.mysellauth.com
- Releases: https://github.com/dstweaks/DsTweaks-App/releases
