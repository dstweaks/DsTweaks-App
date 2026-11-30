using System.Text.Json;
using Microsoft.Win32;

namespace DsTweaksNative.Models;

public enum TweakKind
{
    Registry,
    PowerPlan,
    Dns,
    Action
}

public enum TweakAction
{
    None,
    FlushDns,
    CleanTemp,
    RestorePoint
}

public sealed class RegistryChange
{
    public required RegistryHive Hive { get; init; }
    public required string Path { get; init; }
    public required string Name { get; init; }
    public required RegistryValueKind ValueKind { get; init; }
    public required object OnValue { get; init; }
    public required object OffValue { get; init; }

    public string Key => $"{Hive}|{Path}|{Name}";

    public static RegistryChange Dword(RegistryHive hive, string path, string name, int on, int off) => new()
    {
        Hive = hive,
        Path = path,
        Name = name,
        ValueKind = RegistryValueKind.DWord,
        OnValue = on,
        OffValue = off
    };

    public static RegistryChange Text(RegistryHive hive, string path, string name, string on, string off) => new()
    {
        Hive = hive,
        Path = path,
        Name = name,
        ValueKind = RegistryValueKind.String,
        OnValue = on,
        OffValue = off
    };
}

public sealed class TweakDefinition
{
    public required string Id { get; init; }
    public required string Category { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public TweakKind Kind { get; init; } = TweakKind.Registry;
    public IReadOnlyList<RegistryChange> Changes { get; init; } = [];
    public TweakAction Action { get; init; } = TweakAction.None;
    public bool NeedsRestart { get; init; }
    public string? RestartHint { get; init; }
    public bool IsActionOnly => Kind == TweakKind.Action;
}

public sealed class BackupEntry
{
    public string Hive { get; set; } = "";
    public string Path { get; set; } = "";
    public string Name { get; set; } = "";
    public bool Existed { get; set; }
    public string ValueKind { get; set; } = "";
    public JsonElement? Value { get; set; }
}

public sealed class BackupState
{
    public Dictionary<string, BackupEntry> Registry { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public string? PreviousPowerPlan { get; set; }
    public string? CreatedPowerPlan { get; set; }
    public string? OriginalMenuDelay { get; set; }
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;

    public bool HasAny =>
        Registry.Count > 0 ||
        !string.IsNullOrWhiteSpace(PreviousPowerPlan) ||
        !string.IsNullOrWhiteSpace(CreatedPowerPlan) ||
        !string.IsNullOrWhiteSpace(OriginalMenuDelay);
}
