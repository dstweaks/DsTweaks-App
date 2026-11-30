using System.Net.Http;
using System.Text.Json;

namespace DsTweaksNative.Services;

public sealed record UpdateInfo(string Tag, string Name, string Url, string Body, string AssetUrl, string AssetName);

public sealed class UpdateService
{
    public const string Repository = "dstweaks/DsTweaks-App";
    public const string CurrentVersion = "1.0.0";

    private static readonly HttpClient Client = new()
    {
        Timeout = TimeSpan.FromSeconds(20)
    };

    static UpdateService()
    {
        Client.DefaultRequestHeaders.UserAgent.ParseAdd("DS-Tweaks/1.0");
        Client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
    }

    public static async Task<UpdateInfo?> GetLatestAsync(CancellationToken ct = default)
    {
        var url = $"https://api.github.com/repos/{Repository}/releases/latest";
        using var response = await Client.GetAsync(url, ct);
        if (!response.IsSuccessStatusCode) return null;

        await using var stream = await response.Content.ReadAsStreamAsync(ct);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
        var root = document.RootElement;
        var tag = root.TryGetProperty("tag_name", out var tagElement) ? tagElement.GetString() ?? "" : "";
        var name = root.TryGetProperty("name", out var nameElement) ? nameElement.GetString() ?? "" : "";
        var html = root.TryGetProperty("html_url", out var htmlElement) ? htmlElement.GetString() ?? "" : "";
        var body = root.TryGetProperty("body", out var bodyElement) ? bodyElement.GetString() ?? "" : "";

        var assetUrl = "";
        var assetName = "";
        if (root.TryGetProperty("assets", out var assets) && assets.ValueKind == JsonValueKind.Array)
        {
            foreach (var asset in assets.EnumerateArray())
            {
                var candidate = asset.TryGetProperty("name", out var assetNameElement)
                    ? assetNameElement.GetString() ?? ""
                    : "";
                if (!candidate.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) &&
                    !candidate.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) &&
                    !candidate.EndsWith(".msi", StringComparison.OrdinalIgnoreCase))
                    continue;

                assetName = candidate;
                assetUrl = asset.TryGetProperty("browser_download_url", out var downloadElement)
                    ? downloadElement.GetString() ?? ""
                    : "";
                break;
            }
        }

        return new UpdateInfo(tag, name, html, body, assetUrl, assetName);
    }

    public static bool IsNewer(string latest, string current)
    {
        var a = ParseVersion(latest);
        var b = ParseVersion(current);
        for (var i = 0; i < Math.Max(a.Count, b.Count); i++)
        {
            var x = i < a.Count ? a[i] : 0;
            var y = i < b.Count ? b[i] : 0;
            if (x > y) return true;
            if (x < y) return false;
        }
        return false;
    }

    private static List<int> ParseVersion(string value)
    {
        var cleaned = value.TrimStart('v', 'V');
        return cleaned
            .Split(new[] { '.', '-', '+' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(part => int.TryParse(part, out var number) ? number : 0)
            .ToList();
    }
}
