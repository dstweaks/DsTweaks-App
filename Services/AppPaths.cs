using System.IO;

namespace DsTweaksNative.Services;

public static class AppPaths
{
    public static string DataDir
    {
        get
        {
            var dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "DSTweaks");
            Directory.CreateDirectory(dir);
            return dir;
        }
    }

    public static string BackupFile => Path.Combine(DataDir, "backup.json");
    public static string DnsBackupFile => Path.Combine(DataDir, "dns-backup.json");
    public static string SettingsFile => Path.Combine(DataDir, "settings.json");
    public static string LogFile => Path.Combine(DataDir, "app.log");

    public static string ExecutablePath
    {
        get
        {
            var path = Environment.ProcessPath;
            if (!string.IsNullOrWhiteSpace(path)) return path;
            return Path.Combine(AppContext.BaseDirectory, "DSTweaks.exe");
        }
    }
}
