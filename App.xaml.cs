using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace DsTweaksNative;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnUnhandledException;
    }

    private static void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        try
        {
            File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "unhandled.txt"), e.Exception.ToString());
        }
        catch
        {
            // Ignore logging failures.
        }

        MessageBox.Show(
            e.Exception.Message,
            "DS Tweaks",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
        e.Handled = true;
    }
}
