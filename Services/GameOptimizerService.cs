using System.Diagnostics;
using DsTweaksNative.Models;

namespace DsTweaksNative.Services;

public static class GameOptimizerService
{
    private static readonly HashSet<string> Excluded = new(StringComparer.OrdinalIgnoreCase)
    {
        "explorer", "SearchHost", "StartMenuExperienceHost", "ShellExperienceHost",
        "TextInputHost", "ApplicationFrameHost", "SystemSettings", "LockApp",
        "Taskmgr", "DSTweaks", "devenv", "Code"
    };

    public static List<GameProcess> GetProcesses()
    {
        var result = new List<GameProcess>();
        var currentPid = Environment.ProcessId;

        foreach (var process in Process.GetProcesses())
        {
            try
            {
                if (process.Id == currentPid) continue;
                if (process.MainWindowHandle == IntPtr.Zero) continue;
                if (string.IsNullOrWhiteSpace(process.MainWindowTitle)) continue;
                if (Excluded.Contains(process.ProcessName)) continue;

                var path = process.MainModule?.FileName;
                if (string.IsNullOrWhiteSpace(path)) continue;

                result.Add(new GameProcess
                {
                    Pid = process.Id,
                    Name = process.ProcessName,
                    Title = process.MainWindowTitle.Trim(),
                    ExePath = path
                });
            }
            catch
            {
                // Access denied or the process exited while scanning.
            }
            finally
            {
                process.Dispose();
            }
        }

        return result
            .GroupBy(p => p.ExePath, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static bool SetRuntimeCpuPriority(int pid, bool high)
    {
        try
        {
            using var process = Process.GetProcessById(pid);
            process.PriorityClass = high ? ProcessPriorityClass.High : ProcessPriorityClass.Normal;
            return true;
        }
        catch
        {
            return false;
        }
    }
}
