using System.Text.Json;
using Microsoft.Win32;
using DsTweaksNative.Models;

namespace DsTweaksNative.Services;

public static class RegistryService
{
    public readonly record struct ReadResult(bool Exists, object? Value, RegistryValueKind Kind);

    public static ReadResult Read(RegistryChange change)
    {
        using var baseKey = RegistryKey.OpenBaseKey(change.Hive, RegistryView.Default);
        using var key = baseKey.OpenSubKey(change.Path, writable: false);
        if (key is null) return new ReadResult(false, null, RegistryValueKind.Unknown);

        var names = key.GetValueNames();
        if (!names.Any(n => string.Equals(n, change.Name, StringComparison.OrdinalIgnoreCase)))
            return new ReadResult(false, null, RegistryValueKind.Unknown);

        var kind = key.GetValueKind(change.Name);
        var value = key.GetValue(change.Name, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
        return new ReadResult(true, value, kind);
    }

    public static void Write(RegistryChange change, object? value)
    {
        using var baseKey = RegistryKey.OpenBaseKey(change.Hive, RegistryView.Default);
        using var key = baseKey.CreateSubKey(change.Path, writable: true)
            ?? throw new InvalidOperationException($"Could not open registry key: {change.Path}");

        var normalized = Normalize(value, change.ValueKind);
        key.SetValue(change.Name, normalized, change.ValueKind);
    }

    public static void Delete(RegistryChange change)
    {
        using var baseKey = RegistryKey.OpenBaseKey(change.Hive, RegistryView.Default);
        using var key = baseKey.OpenSubKey(change.Path, writable: true);
        if (key is null) return;
        if (key.GetValueNames().Any(n => string.Equals(n, change.Name, StringComparison.OrdinalIgnoreCase)))
            key.DeleteValue(change.Name, throwOnMissingValue: false);
    }

    public static bool Matches(RegistryChange change, object expected)
    {
        var current = Read(change);
        if (!current.Exists) return false;
        return ValuesEqual(current.Value, expected, change.ValueKind);
    }

    public static bool ValuesEqual(object? a, object? b, RegistryValueKind kind)
    {
        if (a is null || b is null) return a is null && b is null;
        return kind switch
        {
            RegistryValueKind.DWord => Convert.ToInt32(a) == Convert.ToInt32(b),
            RegistryValueKind.QWord => Convert.ToInt64(a) == Convert.ToInt64(b),
            RegistryValueKind.Binary => ((byte[])a).SequenceEqual((byte[])b),
            RegistryValueKind.MultiString => ((string[])a).SequenceEqual((string[])b),
            _ => string.Equals(Convert.ToString(a), Convert.ToString(b), StringComparison.Ordinal)
        };
    }

    public static JsonElement? Serialize(object? value)
        => value is null ? null : JsonSerializer.SerializeToElement(value);

    public static object? Deserialize(JsonElement? element, RegistryValueKind kind)
    {
        if (element is null) return null;
        var value = element.Value;
        return kind switch
        {
            RegistryValueKind.DWord => value.GetInt32(),
            RegistryValueKind.QWord => value.GetInt64(),
            RegistryValueKind.Binary => value.GetBytesFromBase64(),
            RegistryValueKind.MultiString => value.EnumerateArray().Select(x => x.GetString() ?? "").ToArray(),
            _ => value.GetString() ?? ""
        };
    }

    private static object Normalize(object? value, RegistryValueKind kind)
    {
        return kind switch
        {
            RegistryValueKind.DWord => Convert.ToInt32(value ?? 0),
            RegistryValueKind.QWord => Convert.ToInt64(value ?? 0),
            RegistryValueKind.Binary => value as byte[] ?? [],
            RegistryValueKind.MultiString => value as string[] ?? [Convert.ToString(value) ?? ""],
            RegistryValueKind.ExpandString => Convert.ToString(value) ?? "",
            _ => Convert.ToString(value) ?? ""
        };
    }
}
