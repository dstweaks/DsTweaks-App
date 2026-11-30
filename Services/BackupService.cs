using System.IO;
using System.Text.Json;
using DsTweaksNative.Models;

namespace DsTweaksNative.Services;

public sealed class BackupService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private BackupState _state;

    public BackupService()
    {
        _state = Load();
    }

    public BackupState State => _state;
    public bool HasAny => _state.HasAny;

    private static BackupState Load()
    {
        try
        {
            if (!File.Exists(AppPaths.BackupFile)) return new BackupState();
            var json = File.ReadAllText(AppPaths.BackupFile);
            return JsonSerializer.Deserialize<BackupState>(json, JsonOptions) ?? new BackupState();
        }
        catch
        {
            return new BackupState();
        }
    }

    private void Save()
    {
        _state.UpdatedUtc = DateTime.UtcNow;
        File.WriteAllText(AppPaths.BackupFile, JsonSerializer.Serialize(_state, JsonOptions));
    }

    public void EnsureRegistryBackup(RegistryChange change)
    {
        if (_state.Registry.ContainsKey(change.Key)) return;
        var current = RegistryService.Read(change);
        _state.Registry[change.Key] = new BackupEntry
        {
            Hive = change.Hive.ToString(),
            Path = change.Path,
            Name = change.Name,
            Existed = current.Exists,
            ValueKind = current.Kind.ToString(),
            Value = current.Exists ? RegistryService.Serialize(current.Value) : null
        };
        Save();
    }

    public void RestoreTweak(TweakDefinition tweak)
    {
        foreach (var change in tweak.Changes)
        {
            if (_state.Registry.TryGetValue(change.Key, out var entry))
            {
                RestoreEntry(change, entry);
                _state.Registry.Remove(change.Key);
            }
            else
            {
                RegistryService.Write(change, change.OffValue);
            }
        }
        Save();
    }

    public void EnsurePowerPlanBackup(string previousPlan)
    {
        if (!string.IsNullOrWhiteSpace(_state.PreviousPowerPlan)) return;
        _state.PreviousPowerPlan = previousPlan;
        Save();
    }

    public void SetCreatedPowerPlan(string? createdPlan)
    {
        _state.CreatedPowerPlan = createdPlan;
        Save();
    }

    public void EnsureMenuDelayBackup(string? original)
    {
        if (_state.OriginalMenuDelay is not null) return;
        _state.OriginalMenuDelay = original ?? "";
        Save();
    }

    public string? RestoreMenuDelay()
    {
        var original = _state.OriginalMenuDelay;
        _state.OriginalMenuDelay = null;
        Save();
        return original;
    }

    public (string? Previous, string? Created) TakePowerPlanBackup()
    {
        var previous = _state.PreviousPowerPlan;
        var created = _state.CreatedPowerPlan;
        _state.PreviousPowerPlan = null;
        _state.CreatedPowerPlan = null;
        Save();
        return (previous, created);
    }

    public string? TakeMenuDelayBackup()
    {
        var original = _state.OriginalMenuDelay;
        _state.OriginalMenuDelay = null;
        Save();
        return original;
    }

    public void RestoreAll()
    {
        foreach (var entry in _state.Registry.Values)
        {
            try
            {
                RestoreEntryRaw(entry);
            }
            catch
            {
                // Continue restoring the remaining values.
            }
        }
        _state.Registry.Clear();
        _state.PreviousPowerPlan = null;
        _state.CreatedPowerPlan = null;
        _state.OriginalMenuDelay = null;
        Save();
    }

    private void RestoreEntry(RegistryChange change, BackupEntry entry)
    {
        if (!entry.Existed)
        {
            RegistryService.Delete(change);
            return;
        }

        var kind = Enum.TryParse<Microsoft.Win32.RegistryValueKind>(entry.ValueKind, out var parsed)
            ? parsed
            : change.ValueKind;
        var value = RegistryService.Deserialize(entry.Value, kind);
        RegistryService.Write(change, value);
    }

    private void RestoreEntryRaw(BackupEntry entry)
    {
        if (!Enum.TryParse<Microsoft.Win32.RegistryHive>(entry.Hive, out var hive)) return;
        if (!Enum.TryParse<Microsoft.Win32.RegistryValueKind>(entry.ValueKind, out var kind)) return;
        var change = new RegistryChange
        {
            Hive = hive,
            Path = entry.Path,
            Name = entry.Name,
            ValueKind = kind,
            OnValue = "",
            OffValue = ""
        };
        RestoreEntry(change, entry);
    }
}
