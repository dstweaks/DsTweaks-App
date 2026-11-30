using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;

namespace DsTweaksNative.Services;

public sealed class DnsBackupEntry
{
    public int InterfaceIndex { get; set; }
    public string Alias { get; set; } = "";
    public string Family { get; set; } = "IPv4";
    public string[] Servers { get; set; } = [];
    public string Dhcp { get; set; } = "Disabled";
}

public sealed class DnsStatusEntry
{
    public string Alias { get; set; } = "";
    public string[] Servers { get; set; } = [];
}

public sealed class DnsService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public bool HasBackup => File.Exists(AppPaths.DnsBackupFile);

    public bool IsCloudflareActive()
    {
        var result = RunScript(StatusScript);
        if (result.ExitCode != 0) return false;

        try
        {
            var text = result.Output.Trim();
            if (string.IsNullOrWhiteSpace(text)) return false;
            var entries = JsonSerializer.Deserialize<List<DnsStatusEntry>>(text, JsonOptions);
            if (entries is null || entries.Count == 0) return false;
            return entries.All(e =>
                e.Servers.Contains("1.1.1.1", StringComparer.OrdinalIgnoreCase) &&
                e.Servers.Contains("1.0.0.1", StringComparer.OrdinalIgnoreCase));
        }
        catch
        {
            return false;
        }
    }

    public TweakResult ApplyCloudflare()
    {
        try
        {
            if (!HasBackup)
            {
                var backup = RunScript(BackupScript);
                if (backup.ExitCode != 0)
                    return new TweakResult(false, CleanError(backup.Error));

                var entries = JsonSerializer.Deserialize<List<DnsBackupEntry>>(
                    backup.Output.Trim(), JsonOptions);
                if (entries is null || entries.Count == 0)
                    return new TweakResult(false, "No active physical network adapters were found.");

                File.WriteAllText(AppPaths.DnsBackupFile, JsonSerializer.Serialize(entries, JsonOptions));
            }

            var set = RunScript(SetScript);
            if (set.ExitCode != 0)
                return new TweakResult(false, CleanError(set.Error));

            return new TweakResult(true, "Cloudflare DNS applied. Revert restores your previous DNS.");
        }
        catch (Exception ex)
        {
            return new TweakResult(false, ex.Message);
        }
    }

    public TweakResult RestoreAll()
    {
        try
        {
            if (!HasBackup)
                return new TweakResult(true, "DNS was already using its original settings.");

            var text = File.ReadAllText(AppPaths.DnsBackupFile);
            var entries = JsonSerializer.Deserialize<List<DnsBackupEntry>>(text, JsonOptions);
            if (entries is null)
            {
                File.Delete(AppPaths.DnsBackupFile);
                return new TweakResult(true, "DNS backup cleared.");
            }

            var result = RunScript(BuildRestoreScript(entries));
            if (result.ExitCode != 0)
                return new TweakResult(false, CleanError(result.Error));

            File.Delete(AppPaths.DnsBackupFile);
            return new TweakResult(true, "Previous DNS settings restored.");
        }
        catch (Exception ex)
        {
            return new TweakResult(false, ex.Message);
        }
    }

    private static string BuildRestoreScript(IEnumerable<DnsBackupEntry> entries)
    {
        var lines = new List<string> { "$ErrorActionPreference = 'SilentlyContinue'" };
        foreach (var entry in entries)
        {
            if (string.IsNullOrWhiteSpace(entry.Family)) continue;
            if (string.Equals(entry.Dhcp, "Enabled", StringComparison.OrdinalIgnoreCase) || entry.Servers.Length == 0)
            {
                lines.Add($"Set-DnsClientServerAddress -InterfaceIndex {entry.InterfaceIndex} -AddressFamily {entry.Family} -ResetServerAddresses -ErrorAction SilentlyContinue");
            }
            else
            {
                var servers = string.Join(",", entry.Servers.Select(s => "'" + s.Replace("'", "''") + "'"));
                lines.Add($"Set-DnsClientServerAddress -InterfaceIndex {entry.InterfaceIndex} -AddressFamily {entry.Family} -ServerAddresses @({servers}) -ErrorAction SilentlyContinue");
            }
        }
        lines.Add("ipconfig /flushdns | Out-Null");
        lines.Add("Write-Output 'OK'");
        return string.Join("\r\n", lines);
    }

    private static (int ExitCode, string Output, string Error) RunScript(string script)
    {
        var path = Path.Combine(Path.GetTempPath(), "dstweaks-dns-" + Guid.NewGuid().ToString("N") + ".ps1");
        File.WriteAllText(path, script, new UTF8Encoding(false));

        try
        {
            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoProfile -ExecutionPolicy Bypass -File \"{path}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8
                }
            };
            process.Start();
            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            process.WaitForExit(30000);
            return (process.HasExited ? process.ExitCode : -1, output, error);
        }
        finally
        {
            try { File.Delete(path); } catch { }
        }
    }

    private static string CleanError(string error)
    {
        var text = error.Trim();
        return string.IsNullOrWhiteSpace(text) ? "Could not change DNS settings." : text;
    }

    private const string StatusScript = """
$ErrorActionPreference = 'SilentlyContinue'
$adapters = @(Get-NetAdapter -Physical | Where-Object { $_.Status -eq 'Up' })
$out = @()
foreach ($a in $adapters) {
    $dns = @(Get-DnsClientServerAddress -InterfaceIndex $a.ifIndex -AddressFamily IPv4 |
        Select-Object -ExpandProperty ServerAddresses)
    if ($dns.Count -gt 0) {
        $out += [pscustomobject]@{ Alias = $a.Name; Servers = $dns }
    }
}
$out | ConvertTo-Json -Compress -Depth 4
""";

    private const string BackupScript = """
$ErrorActionPreference = 'Stop'
$adapters = @(Get-NetAdapter -Physical | Where-Object { $_.Status -eq 'Up' })
$out = @()
foreach ($a in $adapters) {
    foreach ($family in @('IPv4', 'IPv6')) {
        try {
            $dns = @(Get-DnsClientServerAddress -InterfaceIndex $a.ifIndex -AddressFamily $family -ErrorAction SilentlyContinue |
                Select-Object -ExpandProperty ServerAddresses)
            $ip = Get-NetIPInterface -InterfaceIndex $a.ifIndex -AddressFamily $family -ErrorAction SilentlyContinue
            $dhcp = if ($ip) { $ip.Dhcp.ToString() } else { 'Disabled' }
            $out += [pscustomobject]@{
                InterfaceIndex = $a.ifIndex
                Alias = $a.Name
                Family = $family
                Servers = $dns
                Dhcp = $dhcp
            }
        } catch {}
    }
}
$out | ConvertTo-Json -Compress -Depth 4
""";

    private const string SetScript = """
$ErrorActionPreference = 'Stop'
$adapters = @(Get-NetAdapter -Physical | Where-Object { $_.Status -eq 'Up' })
if ($adapters.Count -eq 0) { throw 'No active physical network adapters found.' }
$ok = 0
foreach ($a in $adapters) {
    try {
        Set-DnsClientServerAddress -InterfaceIndex $a.ifIndex -AddressFamily IPv4 `
            -ServerAddresses @('1.1.1.1', '1.0.0.1') -ErrorAction Stop
        $ok++
    } catch {}
    try {
        Set-DnsClientServerAddress -InterfaceIndex $a.ifIndex -AddressFamily IPv6 `
            -ServerAddresses @('2606:4700:4700::1111', '2606:4700:4700::1001') -ErrorAction Stop
        $ok++
    } catch {}
}
if ($ok -eq 0) { throw 'Could not set DNS on any active adapter.' }
ipconfig /flushdns | Out-Null
Write-Output "OK:$ok"
""";
}
