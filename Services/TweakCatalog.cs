using DsTweaksNative.Models;
using Microsoft.Win32;

namespace DsTweaksNative.Services;

public static class TweakCatalog
{
    private const RegistryHive Hkcu = RegistryHive.CurrentUser;
    private const RegistryHive Hklm = RegistryHive.LocalMachine;
    private const string Sp = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile";
    private const string Cdm = @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager";

    public static IReadOnlyList<TweakDefinition> Build() =>
    [
        // System
        new TweakDefinition
        {
            Id = "powerplan",
            Category = "System",
            Title = "Ultimate Performance Power Plan",
            Description = "Keeps clocks high and prevents the CPU from parking cores during games and heavy work.",
            Kind = TweakKind.PowerPlan,
            NeedsRestart = false
        },
        new TweakDefinition
        {
            Id = "telemetry",
            Category = "System",
            Title = "Disable Telemetry",
            Description = "Turns off Windows diagnostic telemetry and tailored experiences.",
            Changes =
            [
                RegistryChange.Dword(Hklm, @"SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", 0, 1),
                RegistryChange.Dword(Hkcu, @"Software\Microsoft\Windows\CurrentVersion\Privacy", "TailoredExperiencesWithDiagnosticDataEnabled", 0, 1)
            ]
        },
        new TweakDefinition
        {
            Id = "tips",
            Category = "System",
            Title = "Disable Windows Tips & Suggestions",
            Description = "Stops suggested apps, tips and promotional content from appearing in Windows.",
            Changes =
            [
                RegistryChange.Dword(Hkcu, Cdm, "SubscribedContent-338389Enabled", 0, 1),
                RegistryChange.Dword(Hkcu, Cdm, "SubscribedContent-310093Enabled", 0, 1),
                RegistryChange.Dword(Hkcu, Cdm, "SubscribedContent-338388Enabled", 0, 1),
                RegistryChange.Dword(Hkcu, Cdm, "SystemPaneSuggestionsEnabled", 0, 1),
                RegistryChange.Dword(Hkcu, Cdm, "SilentInstalledAppsEnabled", 0, 1),
                RegistryChange.Dword(Hkcu, Cdm, "SoftLandingEnabled", 0, 1)
            ]
        },
        new TweakDefinition
        {
            Id = "adid",
            Category = "System",
            Title = "Disable Advertising ID",
            Description = "Stops apps from using a unique advertising ID to personalize ads.",
            Changes =
            [
                RegistryChange.Dword(Hkcu, @"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo", "Enabled", 0, 1)
            ]
        },
        new TweakDefinition
        {
            Id = "backgroundapps",
            Category = "System",
            Title = "Stop Background Store Apps",
            Description = "Prevents Store apps from running in the background when they are closed.",
            Changes =
            [
                RegistryChange.Dword(Hkcu, @"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", 1, 0),
                RegistryChange.Dword(Hkcu, @"Software\Microsoft\Windows\CurrentVersion\Search", "BackgroundAppGlobalToggle", 0, 1)
            ]
        },
        new TweakDefinition
        {
            Id = "visualfx",
            Category = "System",
            Title = "Best Performance Visual Effects",
            Description = "Turns off window and taskbar animations and favors performance over appearance.",
            NeedsRestart = true,
            Changes =
            [
                RegistryChange.Dword(Hkcu, @"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects", "VisualFXSetting", 2, 0),
                RegistryChange.Text(Hkcu, @"Control Panel\Desktop\WindowMetrics", "MinAnimate", "0", "1"),
                RegistryChange.Dword(Hkcu, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarAnimations", 0, 1)
            ]
        },
        new TweakDefinition
        {
            Id = "transparency",
            Category = "System",
            Title = "Disable Transparency",
            Description = "Removes translucent window effects, which can help on integrated graphics.",
            Changes =
            [
                RegistryChange.Dword(Hkcu, @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", 0, 1)
            ]
        },
        new TweakDefinition
        {
            Id = "startupdelay",
            Category = "System",
            Title = "Remove Startup App Delay",
            Description = "Launches startup apps immediately instead of waiting about 10 seconds.",
            Changes =
            [
                RegistryChange.Dword(Hkcu, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize", "StartupDelayInMSec", 0, 10000)
            ]
        },

        // Gaming
        new TweakDefinition
        {
            Id = "gamemode",
            Category = "Gaming",
            Title = "Enable Game Mode",
            Description = "Prioritizes the game in the foreground and holds back background work while you play.",
            Changes =
            [
                RegistryChange.Dword(Hkcu, @"Software\Microsoft\GameBar", "AutoGameModeEnabled", 1, 0),
                RegistryChange.Dword(Hkcu, @"Software\Microsoft\GameBar", "AllowAutoGameMode", 1, 0)
            ]
        },
        new TweakDefinition
        {
            Id = "gamedvr",
            Category = "Gaming",
            Title = "Disable Game DVR",
            Description = "Stops Xbox background recording that can quietly cost frames.",
            Changes =
            [
                RegistryChange.Dword(Hkcu, @"System\GameConfigStore", "GameDVR_Enabled", 0, 1),
                RegistryChange.Dword(Hkcu, @"Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", 0, 1)
            ]
        },
        new TweakDefinition
        {
            Id = "gamebar",
            Category = "Gaming",
            Title = "Disable Xbox Game Bar",
            Description = "Turns off the Game Bar startup panel and the Nexus overlay.",
            Changes =
            [
                RegistryChange.Dword(Hkcu, @"Software\Microsoft\GameBar", "ShowStartupPanel", 0, 1),
                RegistryChange.Dword(Hkcu, @"Software\Microsoft\GameBar", "UseNexusForGameBarEnabled", 0, 1)
            ]
        },
        new TweakDefinition
        {
            Id = "gamepriority",
            Category = "Gaming",
            Title = "High Priority for Games",
            Description = "Raises the Windows multimedia Games task priority and responsiveness.",
            NeedsRestart = true,
            Changes =
            [
                RegistryChange.Dword(Hklm, Sp, "SystemResponsiveness", 10, 20),
                RegistryChange.Dword(Hklm, Sp + @"\Tasks\Games", "GPU Priority", 8, 8),
                RegistryChange.Dword(Hklm, Sp + @"\Tasks\Games", "Priority", 6, 2),
                RegistryChange.Text(Hklm, Sp + @"\Tasks\Games", "Scheduling Category", "High", "Medium"),
                RegistryChange.Text(Hklm, Sp + @"\Tasks\Games", "SFIO Priority", "High", "Normal")
            ]
        },
        new TweakDefinition
        {
            Id = "hags",
            Category = "Gaming",
            Title = "Hardware-Accelerated GPU Scheduling",
            Description = "Lets the GPU manage its own scheduling. Best on newer NVIDIA and AMD cards.",
            NeedsRestart = true,
            Changes =
            [
                RegistryChange.Dword(Hklm, @"SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "HwSchMode", 2, 1)
            ]
        },
        new TweakDefinition
        {
            Id = "mouse",
            Category = "Gaming",
            Title = "Disable Mouse Acceleration",
            Description = "Raw 1:1 pointer input for consistent aim in every game.",
            NeedsRestart = true,
            Changes =
            [
                RegistryChange.Text(Hkcu, @"Control Panel\Mouse", "MouseSpeed", "0", "1"),
                RegistryChange.Text(Hkcu, @"Control Panel\Mouse", "MouseThreshold1", "0", "6"),
                RegistryChange.Text(Hkcu, @"Control Panel\Mouse", "MouseThreshold2", "0", "10")
            ]
        },

        // Network
        new TweakDefinition
        {
            Id = "network",
            Category = "Network",
            Title = "Disable Network Throttling",
            Description = "Stops Windows from throttling the network while multimedia is playing.",
            NeedsRestart = true,
            Changes =
            [
                RegistryChange.Dword(Hklm, Sp, "NetworkThrottlingIndex", -1, 10)
            ]
        },
        new TweakDefinition
        {
            Id = "cloudflare-dns",
            Category = "Network",
            Title = "Cloudflare DNS (1.1.1.1)",
            Description = "Sets active physical adapters to Cloudflare DNS: 1.1.1.1 and 1.0.0.1, plus Cloudflare IPv6 DNS. Your previous DNS is backed up.",
            Kind = TweakKind.Dns
        },
        new TweakDefinition
        {
            Id = "dns",
            Category = "Network",
            Title = "Flush DNS Cache",
            Description = "Clears stale DNS records. Useful when a site or game will not connect.",
            Kind = TweakKind.Action,
            Action = TweakAction.FlushDns
        },

        // Utilities
        new TweakDefinition
        {
            Id = "tempclean",
            Category = "Utilities",
            Title = "Clean Temporary Files",
            Description = "Deletes temporary files from the user and Windows temp folders. Files in use are skipped.",
            Kind = TweakKind.Action,
            Action = TweakAction.CleanTemp
        },
        new TweakDefinition
        {
            Id = "restorepoint",
            Category = "Utilities",
            Title = "Create Restore Point",
            Description = "Snapshots Windows settings before you make changes.",
            Kind = TweakKind.Action,
            Action = TweakAction.RestorePoint
        }
    ];
}
