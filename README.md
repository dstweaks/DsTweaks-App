# DS Tweaks

A lightweight Windows tweaker built with **Neutralinojs + TypeScript**.

No key, no license server, no backend, and no telemetry. Everything runs locally on the PC; the only network call is the optional GitHub Releases update check.

## Features

- 16 reversible tweaks: power plan, Game Mode, Game DVR, game priority, HAGS, mouse acceleration, network throttling, DNS flush, startup delay, menu delay, visual effects, transparency, background apps, temp cleanup, Windows suggestions, advertising ID.
- **Live Mode**: close selected background apps and switch to maximum performance.
- **Startup Apps**: enable or disable startup entries with the same StartupApproved flags as Task Manager.
- **Fortnite profile**: high CPU priority, strong GPU preference, Game Mode, no background recording.
- **Purple accent themes**.
- Every registry value is backed up before it is written; **Revert all** restores the original values and power plan.
- Optional Windows restore point before applying.

## Build

Requirements: Node.js 20+ and Windows 10/11.

```powershell
npm install
npm run build
npm run start       # development
npm run release     # build the distributable
```

The release output is written to `dist/`.

## Updates

The app checks `dstweaks/DsTweaks-App` on GitHub Releases when you open the **About** tab. It does not auto-install anything.

## Links

- Discord: https://discord.gg/dstweaks
- Store: https://ds-tweaks.mysellauth.com
- Releases: https://github.com/dstweaks/DsTweaks-App/releases

## Notes

- Requires the Microsoft Edge WebView2 runtime (already present on most Windows 10/11 PCs).
- Temp-file cleanup and DNS flushing cannot be undone; everything else is backed up.
- This is an independent TypeScript/Neutralino build, not affiliated with any other tweaker.
