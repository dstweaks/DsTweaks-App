using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using DsTweaksNative.Services;
using DsTweaksNative.ViewModels;

namespace DsTweaksNative;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly SystemMonitor _monitor;

    public MainWindow()
    {
        InitializeComponent();

        _viewModel = new MainViewModel();
        DataContext = _viewModel;

        _monitor = new SystemMonitor();
        _monitor.SampleReady += (_, sample) => Dispatcher.Invoke(() => _viewModel.ApplySample(sample));

        NavList.SelectionChanged += (_, _) => MainScroll.ScrollToTop();

        Loaded += (_, _) =>
        {
            _viewModel.ApplySavedAccent();
            _monitor.Start();
            ApplyDarkTitleBar();
        };

        Closed += (_, _) => _monitor.Dispose();
    }

    private void ApplyDarkTitleBar()
    {
        try
        {
            var handle = new WindowInteropHelper(this).Handle;
            var enabled = 1;
            DwmSetWindowAttribute(handle, 20, ref enabled, sizeof(int));

            var caption = 0x000F0C0C;
            DwmSetWindowAttribute(handle, 35, ref caption, sizeof(int));
        }
        catch
        {
            // Dark title bar is cosmetic; older Windows versions may not support it.
        }
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
}
