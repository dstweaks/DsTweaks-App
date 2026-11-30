using System.Diagnostics;
using System.IO;
using System.Text;
using DsTweaksNative.Models;
using Microsoft.Win32;

namespace DsTweaksNative.Services;

public readonly record struct TweakResult(bool Success, string Message);

public sealed class TweakService
{
    private readonly BackupService _backup = new();
    private readonly DnsService _dns = new();

    public BackupService Backup => _backup;
    public bool HasBackups => _backup.HasAny || _dns.HasBackup;

    public bool Detect(TweakDefinition definition)
    {
        return definition.Kind switch
        {
            TweakKind.Registry => definition.Changes.Count > 0 &&
                                  definition.Changes.All(c => RegistryService.Matches(c, c.OnValue)),
            TweakKind.PowerPlan => PowerPlanService.IsPerformancePlanActive(),
            TweakKind.Dns => _dns.IsCloudflareActive(),
            _ => false
        };
    }

    public TweakResult Set(TweakItem item, bool on)
    {
        var definition = item.Definition;
        try
        {
            if (definition.Kind == TweakKind.PowerPlan)
                return SetPowerPlan(on);

            if (definition.Kind == TweakKind.Dns)
                return on ? _dns.ApplyCloudflare() : _dns.RestoreAll();

            if (definition.Kind != TweakKind.Registry)
                return new TweakResult(false, "This item is action-only.");

            if (on)
            {
                foreach (var change in definition.Changes)
                {
                    _backup.EnsureRegistryBackup(change);
                    RegistryService.Write(change, change.OnValue);
                }
                return new TweakResult(true, definition.NeedsRestart ? "Applied. Restart to finish." : "Applied.");
            }

            _backup.RestoreTweak(definition);
            return new TweakResult(true, "Reverted.");
        }
        catch (Exception ex)
        {
            return new TweakResult(false, ex.Message);
        }
    }

    private TweakResult SetPowerPlan(bool on)
    {
        if (on)
        {
            var active = PowerPlanService.GetActive();
            if (!string.IsNullOrWhiteSpace(active.Guid))
                _backup.EnsurePowerPlanBackup(active.Guid);

            var (guid, wasCreated) = PowerPlanService.EnsureUltimate();
            if (!PowerPlanService.SetActive(guid))
            {
                if (!PowerPlanService.SetActive(PowerPlanService.HighPerformanceGuid))
                    return new TweakResult(false, "Could not activate a performance power plan.");
                _backup.SetCreatedPowerPlan(null);
                return new TweakResult(true, "High Performance activated.");
            }

            _backup.SetCreatedPowerPlan(wasCreated ? guid : null);
            return new TweakResult(true, "Ultimate Performance activated.");
        }

        var (previousPlan, createdPlan) = _backup.TakePowerPlanBackup();
        if (!string.IsNullOrWhiteSpace(previousPlan))
            PowerPlanService.SetActive(previousPlan);
        else
            PowerPlanService.SetActive(PowerPlanService.BalancedGuid);

        if (!string.IsNullOrWhiteSpace(createdPlan))
            PowerPlanService.Delete(createdPlan);

        return new TweakResult(true, "Previous power plan restored.");
    }

    public TweakResult RunAction(TweakItem item)
    {
        try
        {
            return item.Definition.Action switch
            {
                TweakAction.FlushDns => FlushDns(),
                TweakAction.CleanTemp => CleanTemp(),
                TweakAction.RestorePoint => CreateRestorePoint(),
                _ => new TweakResult(false, "Unknown action.")
            };
        }
        catch (Exception ex)
        {
            return new TweakResult(false, ex.Message);
        }
    }

    public string GetMenuDelay()
    {
        const string path = @"Control Panel\Desktop";
        using var key = Registry.CurrentUser.OpenSubKey(path, writable: false);
        var value = key?.GetValue("MenuShowDelay", "400", RegistryValueOptions.DoNotExpandEnvironmentNames);
        return Convert.ToString(value) ?? "400";
    }

    public TweakResult ApplyMenuDelay(int value)
    {
        try
        {
            const string path = @"Control Panel\Desktop";
            using var key = Registry.CurrentUser.OpenSubKey(path, writable: false);
            var original = key?.GetValue("MenuShowDelay", null, RegistryValueOptions.DoNotExpandEnvironmentNames);
            if (original is not null)
                _backup.EnsureMenuDelayBackup(Convert.ToString(original));

            using var writable = Registry.CurrentUser.CreateSubKey(path, writable: true)
                ?? throw new InvalidOperationException("Could not open the Desktop registry key.");
            writable.SetValue("MenuShowDelay", value.ToString(), RegistryValueKind.String);
            return new TweakResult(true, $"Menu delay set to {value} ms.");
        }
        catch (Exception ex)
        {
            return new TweakResult(false, ex.Message);
        }
    }

    public TweakResult RevertAll()
    {
        try
        {
            var previous = _backup.State.PreviousPowerPlan;
            var created = _backup.State.CreatedPowerPlan;
            var menuDelay = _backup.State.OriginalMenuDelay;

            _backup.RestoreAll();

            if (!string.IsNullOrWhiteSpace(previous))
                PowerPlanService.SetActive(previous);
            if (!string.IsNullOrWhiteSpace(created))
                PowerPlanService.Delete(created);
            if (menuDelay is not null)
            {
                const string path = @"Control Panel\Desktop";
                using var key = Registry.CurrentUser.CreateSubKey(path, writable: true);
                key?.SetValue("MenuShowDelay", menuDelay, RegistryValueKind.String);
            }

            var dnsMessage = "";
            if (_dns.HasBackup)
            {
                var dns = _dns.RestoreAll();
                if (!dns.Success) return dns;
                dnsMessage = " " + dns.Message;
            }

            return new TweakResult(true, "All backed-up changes were restored." + dnsMessage);
        }
        catch (Exception ex)
        {
            return new TweakResult(false, ex.Message);
        }
    }

    private const string GameIfeoRoot = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options";
    private const string GameGpuPrefs = @"Software\Microsoft\DirectX\UserGpuPreferences";

    public bool IsGameCpuHigh(string exePath)
    {
        if (string.IsNullOrWhiteSpace(exePath)) return false;
        return RegistryService.Matches(GameCpuChange(exePath), 3);
    }

    public bool IsGameGpuHigh(string exePath)
    {
        if (string.IsNullOrWhiteSpace(exePath)) return false;
        var read = RegistryService.Read(GameGpuChange(exePath));
        return read.Exists &&
               Convert.ToString(read.Value)?.Contains("GpuPreference=2", StringComparison.OrdinalIgnoreCase) == true;
    }

    public TweakResult ApplyGameProfile(string exePath, bool highCpu, bool highGpu, int? pid)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(exePath))
                return new TweakResult(false, "Select a running game first.");

            var cpuChange = GameCpuChange(exePath);
            var gpuChange = GameGpuChange(exePath);

            if (highCpu)
            {
                _backup.EnsureRegistryBackup(cpuChange);
                RegistryService.Write(cpuChange, 3);
            }
            else
            {
                _backup.RestoreTweak(GameDefinition("game-cpu", "Game CPU priority", cpuChange));
            }

            if (highGpu)
            {
                _backup.EnsureRegistryBackup(gpuChange);
                RegistryService.Write(gpuChange, "GpuPreference=2;");
            }
            else
            {
                _backup.RestoreTweak(GameDefinition("game-gpu", "Game GPU preference", gpuChange));
            }

            var runtimeApplied = false;
            if (pid is > 0)
                runtimeApplied = GameOptimizerService.SetRuntimeCpuPriority(pid.Value, highCpu);

            var message = highCpu || highGpu
                ? "Game profile applied. GPU preference takes effect the next time the game launches."
                : "Game profile cleared.";
            if (pid is > 0 && highCpu && !runtimeApplied)
                message += " The running process could not be reprioritized.";

            return new TweakResult(true, message);
        }
        catch (Exception ex)
        {
            return new TweakResult(false, ex.Message);
        }
    }

    private static RegistryChange GameCpuChange(string exePath)
    {
        var fileName = Path.GetFileName(exePath);
        return RegistryChange.Dword(
            RegistryHive.LocalMachine,
            $@"{GameIfeoRoot}\{fileName}\PerfOptions",
            "CpuPriorityClass",
            3,
            0);
    }

    private static RegistryChange GameGpuChange(string exePath) => RegistryChange.Text(
        RegistryHive.CurrentUser,
        GameGpuPrefs,
        exePath,
        "GpuPreference=2;",
        "GpuPreference=0;");

    private static TweakDefinition GameDefinition(string id, string title, RegistryChange change) => new()
    {
        Id = id,
        Category = "Game Optimizer",
        Title = title,
        Description = "",
        Changes = [change]
    };

    private static TweakResult FlushDns()
    {
        var result = Run("ipconfig.exe", "/flushdns");
        return result.ExitCode == 0
            ? new TweakResult(true, "DNS cache flushed.")
            : new TweakResult(false, CleanError(result.Error));
    }

    private static TweakResult CleanTemp()
    {
        var roots = new[]
        {
            Path.GetTempPath(),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp")
        };

        var deleted = 0;
        foreach (var root in roots.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!Directory.Exists(root)) continue;
            foreach (var entry in new DirectoryInfo(root).EnumerateFileSystemInfos())
            {
                try
                {
                    if (entry is DirectoryInfo directory)
                    {
                        directory.Delete(recursive: true);
                        deleted++;
                    }
                    else
                    {
                        entry.Delete();
                        deleted++;
                    }
                }
                catch
                {
                    // Files in use are expected to be skipped.
                }
            }
        }

        return new TweakResult(true, $"Removed {deleted} temporary item(s).");
    }

    private static TweakResult CreateRestorePoint()
    {
        var script = "Checkpoint-Computer -Description 'DS Tweaks' -RestorePointType MODIFY_SETTINGS -ErrorAction Stop";
        var result = Run("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -Command \"" + script + "\"");
        return result.ExitCode == 0
            ? new TweakResult(true, "Restore point created.")
            : new TweakResult(false, "Windows could not create a restore point. System Protection may be off.");
    }

    private static (int ExitCode, string Output, string Error) Run(string file, string arguments)
    {
        using var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = file,
                Arguments = arguments,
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
        process.WaitForExit(120000);
        return (process.HasExited ? process.ExitCode : -1, output, error);
    }

    private static string CleanError(string error)
    {
        var text = error.Trim();
        return string.IsNullOrWhiteSpace(text) ? "The operation failed." : text;
    }
}
