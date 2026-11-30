using System.Diagnostics;
using System.Text.RegularExpressions;

namespace DsTweaksNative.Services;

public static class PowerPlanService
{
    public const string HighPerformanceGuid = "8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c";
    public const string BalancedGuid = "381b4222-f694-41f0-9685-ff5bb260df2e";
    private const string UltimateTemplateGuid = "e9a42b02-d5df-448d-aa00-03f14749eb61";
    private const string UltimateName = "DS Ultimate";

    private static readonly Regex GuidRegex = new(
        "([0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12})",
        RegexOptions.Compiled);

    public readonly record struct ActivePlan(string Guid, string Name);

    public static ActivePlan GetActive()
    {
        var result = Run("/getactivescheme");
        var match = GuidRegex.Match(result.Output);
        if (!match.Success) return new ActivePlan("", "");
        var guid = match.Groups[1].Value;
        var nameMatch = Regex.Match(result.Output, @"\(([^)]+)\)");
        var name = nameMatch.Success ? nameMatch.Groups[1].Value.Trim() : "";
        return new ActivePlan(guid, name);
    }

    public static bool IsPerformancePlanActive()
    {
        var active = GetActive();
        return active.Name.Contains("Ultimate", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(active.Guid, HighPerformanceGuid, StringComparison.OrdinalIgnoreCase);
    }

    public static (string Guid, bool Created) EnsureUltimate()
    {
        var list = Run("/list");
        var existing = Regex.Match(
            list.Output,
            @"([0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12})[^\r\n]*DS Ultimate",
            RegexOptions.IgnoreCase);
        if (existing.Success)
            return (existing.Groups[1].Value, false);

        var duplicate = Run($"-duplicatescheme {UltimateTemplateGuid}");
        var match = GuidRegex.Match(duplicate.Output);
        if (!match.Success)
            return (HighPerformanceGuid, false);

        var guid = match.Groups[1].Value;
        Run($"-changename {guid} \"{UltimateName}\"");
        return (guid, true);
    }

    public static bool SetActive(string guid)
        => !string.IsNullOrWhiteSpace(guid) && Run($"/setactive {guid}").ExitCode == 0;

    public static void Delete(string guid)
    {
        if (!string.IsNullOrWhiteSpace(guid))
            Run($"/delete {guid}");
    }

    private static (int ExitCode, string Output, string Error) Run(string arguments)
    {
        try
        {
            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "powercfg.exe",
                    Arguments = arguments,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                }
            };
            process.Start();
            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            process.WaitForExit(8000);
            return (process.HasExited ? process.ExitCode : -1, output, error);
        }
        catch (Exception ex)
        {
            return (-1, "", ex.Message);
        }
    }
}
