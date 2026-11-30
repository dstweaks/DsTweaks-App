using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace DsTweaksNative.Services;

public static class SystemInfoService
{
    public static string CpuName
    {
        get
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
                var name = key?.GetValue("ProcessorNameString") as string ?? "Unknown CPU";
                return Regex.Replace(name, @"\s+", " ").Trim();
            }
            catch
            {
                return "Unknown CPU";
            }
        }
    }

    public static string GpuName
    {
        get
        {
            try
            {
                using var baseKey = Registry.LocalMachine.OpenSubKey(
                    @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}");
                if (baseKey is null) return "Unknown GPU";

                foreach (var subName in baseKey.GetSubKeyNames())
                {
                    if (!int.TryParse(subName, out _)) continue;
                    using var sub = baseKey.OpenSubKey(subName);
                    var name = sub?.GetValue("DriverDesc") as string;
                    if (!string.IsNullOrWhiteSpace(name))
                        return name.Trim();
                }
            }
            catch
            {
                // Fall through to the default label.
            }
            return "Unknown GPU";
        }
    }

    public static int TotalRamGb
    {
        get
        {
            try
            {
                var status = new MEMORYSTATUSEX { dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>() };
                if (!GlobalMemoryStatusEx(ref status)) return 0;
                return (int)Math.Round(status.ullTotalPhys / 1024d / 1024d / 1024d);
            }
            catch
            {
                return 0;
            }
        }
    }

    public static string OsName
    {
        get
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
                var product = key?.GetValue("ProductName") as string ?? "Windows";
                var build = key?.GetValue("CurrentBuildNumber") as string ?? "";
                if (build.Length > 0 && int.TryParse(build, out var number) && number >= 22000 &&
                    product.Contains("Windows 10", StringComparison.OrdinalIgnoreCase))
                    product = product.Replace("Windows 10", "Windows 11", StringComparison.OrdinalIgnoreCase);
                return product;
            }
            catch
            {
                return "Windows";
            }
        }
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX buffer);

    [StructLayout(LayoutKind.Sequential)]
    private struct MEMORYSTATUSEX
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;
    }
}
