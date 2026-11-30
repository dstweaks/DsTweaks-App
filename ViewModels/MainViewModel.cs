using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using DsTweaksNative.Models;
using DsTweaksNative.Services;

namespace DsTweaksNative.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private static readonly SolidColorBrush Green = Frozen("#4ADE80");
    private static readonly SolidColorBrush Red = Frozen("#F87171");
    private static readonly SolidColorBrush Muted = Frozen("#8A8A94");

    private readonly TweakService _tweaks = new();
    private readonly SettingsService _settings = new();
    private readonly SemaphoreSlim _operationGate = new(1, 1);

    private int _selectedTabIndex;
    private double _cpuPercent;
    private double _ramPercent;
    private int _pingMs = -1;
    private int _menuDelayValue = 400;
    private bool _runAtStartup;
    private string _accentHex = "#8B5CF6";
    private string _footerStatus = "Ready";
    private bool _footerIsError;
    private string _updateStatus = "Check for the latest version.";
    private bool _updateAvailable;
    private string _updateUrl = "https://github.com/dstweaks/DsTweaks-App/releases";
    private bool _hasBackup;
    private bool _isTimeConsumerBusy;
    private bool _isOptimizing;
    private GameProcess? _selectedGameProcess;
    private bool _gameCpuHigh;
    private bool _gameGpuHigh;
    private string _gameProfileStatus = "Select a running game.";

    public MainViewModel()
    {
        SystemTweaks = new ObservableCollection<TweakItem>();
        GamingTweaks = new ObservableCollection<TweakItem>();
        NetworkTweaks = new ObservableCollection<TweakItem>();
        UtilityTweaks = new ObservableCollection<TweakItem>();
        AllTweaks = new ObservableCollection<TweakItem>();
        GameProcesses = new ObservableCollection<GameProcess>();
        CpuHistory = new ObservableCollection<double>();
        RamHistory = new ObservableCollection<double>();
        Accents = new ObservableCollection<AccentOption>
        {
            new() { Name = "Purple", Hex = "#8B5CF6" },
            new() { Name = "Violet", Hex = "#7C3AED" },
            new() { Name = "Lilac", Hex = "#C084FC" },
            new() { Name = "Indigo", Hex = "#6366F1" },
            new() { Name = "Magenta", Hex = "#D946EF" },
            new() { Name = "Orchid", Hex = "#E879F9" }
        };

        ToggleTweakCommand = new AsyncRelayCommand(ToggleTweakAsync);
        RunActionCommand = new AsyncRelayCommand(RunActionAsync);
        RevertAllCommand = new AsyncRelayCommand(_ => RevertAllAsync());
        ApplyMenuDelayCommand = new AsyncRelayCommand(_ => ApplyMenuDelayAsync());
        SetAccentCommand = new RelayCommand(SetAccent);
        ToggleStartupCommand = new RelayCommand(_ => RunAtStartup = !RunAtStartup);
        CheckUpdatesCommand = new AsyncRelayCommand(_ => CheckUpdatesAsync());
        OpenReleaseCommand = new RelayCommand(_ => OpenUrl(_updateUrl));
        OpenLinkCommand = new RelayCommand(parameter => OpenUrl(parameter as string));
        OpenDataFolderCommand = new RelayCommand(_ => OpenDataFolder());
        DismissUpdateCommand = new RelayCommand(_ => UpdateAvailable = false);
        OpenTweaksCommand = new RelayCommand(_ => SelectedTabIndex = 1);
        OpenUtilitiesCommand = new RelayCommand(_ => SelectedTabIndex = 5);
        OptimizeNowCommand = new AsyncRelayCommand(_ => OptimizeNowAsync());
        RefreshGameProcessesCommand = new RelayCommand(_ => LoadGameProcesses());
        ApplyGameOptimizerCommand = new AsyncRelayCommand(_ => ApplyGameOptimizerAsync());
        QuickRestorePointCommand = new AsyncRelayCommand(async _ =>
        {
            var item = AllTweaks.FirstOrDefault(t => t.Id == "restorepoint");
            if (item is not null) await RunActionAsync(item);
        });
        QuickRevertCommand = new AsyncRelayCommand(_ => RevertAllAsync());

        LoadTweaks();
        _menuDelayValue = ParseMenuDelay(_tweaks.GetMenuDelay());
        _runAtStartup = StartupService.IsEnabled();
        _accentHex = string.IsNullOrWhiteSpace(_settings.Current.Accent) ? "#8B5CF6" : _settings.Current.Accent;
        _hasBackup = _tweaks.HasBackups;
        CpuName = SystemInfoService.CpuName;
        GpuName = SystemInfoService.GpuName;
        RamTotalText = SystemInfoService.TotalRamGb > 0 ? $"{SystemInfoService.TotalRamGb} GB" : "Unknown";
        OsName = SystemInfoService.OsName;
        ApplyAccent(_accentHex);
        UpdatePageText();
        LoadGameProcesses();
    }

    public ObservableCollection<TweakItem> SystemTweaks { get; }
    public ObservableCollection<TweakItem> GamingTweaks { get; }
    public ObservableCollection<TweakItem> NetworkTweaks { get; }
    public ObservableCollection<TweakItem> UtilityTweaks { get; }
    public ObservableCollection<TweakItem> AllTweaks { get; }
    public ObservableCollection<GameProcess> GameProcesses { get; }
    public ObservableCollection<double> CpuHistory { get; }
    public ObservableCollection<double> RamHistory { get; }
    public ObservableCollection<AccentOption> Accents { get; }

    public ICommand ToggleTweakCommand { get; }
    public ICommand RunActionCommand { get; }
    public ICommand RevertAllCommand { get; }
    public ICommand ApplyMenuDelayCommand { get; }
    public ICommand SetAccentCommand { get; }
    public ICommand ToggleStartupCommand { get; }
    public ICommand CheckUpdatesCommand { get; }
    public ICommand OpenReleaseCommand { get; }
    public ICommand OpenLinkCommand { get; }
    public ICommand OpenDataFolderCommand { get; }
    public ICommand DismissUpdateCommand { get; }
    public ICommand OpenTweaksCommand { get; }
    public ICommand OpenUtilitiesCommand { get; }
    public ICommand OptimizeNowCommand { get; }
    public ICommand RefreshGameProcessesCommand { get; }
    public ICommand ApplyGameOptimizerCommand { get; }
    public ICommand QuickRestorePointCommand { get; }
    public ICommand QuickRevertCommand { get; }

    public bool IsOptimizing
    {
        get => _isOptimizing;
        private set
        {
            if (!Set(ref _isOptimizing, value)) return;
            OnPropertyChanged(nameof(OptimizeNowText));
        }
    }

    public string OptimizeNowText => IsOptimizing ? "Optimizing..." : "Optimize Now";

    public string CpuName { get; } = "Unknown CPU";
    public string GpuName { get; } = "Unknown GPU";
    public string RamTotalText { get; } = "Unknown";
    public string OsName { get; } = "Windows";

    public string ActiveTweaksText =>
        $"{AllTweaks.Count(t => t.IsOn)} of {AllTweaks.Count(t => !t.IsActionOnly)} active";

    public GameProcess? SelectedGameProcess
    {
        get => _selectedGameProcess;
        set
        {
            if (!Set(ref _selectedGameProcess, value)) return;
            OnPropertyChanged(nameof(SelectedGameName));
            OnPropertyChanged(nameof(SelectedGamePath));
            LoadGameProfileState();
        }
    }

    public string SelectedGameName => _selectedGameProcess?.Name ?? "No process selected";
    public string SelectedGamePath => _selectedGameProcess?.ExePath ?? "Launch the game, then press Refresh.";

    public bool GameCpuHigh
    {
        get => _gameCpuHigh;
        set => Set(ref _gameCpuHigh, value);
    }

    public bool GameGpuHigh
    {
        get => _gameGpuHigh;
        set => Set(ref _gameGpuHigh, value);
    }

    public string GameProfileStatus
    {
        get => _gameProfileStatus;
        private set => Set(ref _gameProfileStatus, value);
    }

    public int SelectedTabIndex
    {
        get => _selectedTabIndex;
        set
        {
            if (!Set(ref _selectedTabIndex, value)) return;
            UpdatePageText();
        }
    }

    public string PageTitle { get; private set; } = "Home";
    public string PageSubtitle { get; private set; } = "A quick overview of your PC and the tweaks that are active.";

    public double CpuPercent
    {
        get => _cpuPercent;
        private set
        {
            if (!Set(ref _cpuPercent, value)) return;
            OnPropertyChanged(nameof(CpuText));
            OnPropertyChanged(nameof(CpuHeader));
        }
    }

    public double RamPercent
    {
        get => _ramPercent;
        private set
        {
            if (!Set(ref _ramPercent, value)) return;
            OnPropertyChanged(nameof(RamText));
            OnPropertyChanged(nameof(RamHeader));
        }
    }

    public int PingMs
    {
        get => _pingMs;
        private set
        {
            if (!Set(ref _pingMs, value)) return;
            OnPropertyChanged(nameof(PingText));
            OnPropertyChanged(nameof(PingBrush));
        }
    }

    public string CpuText => $"{CpuPercent:0}%";
    public string RamText => $"{RamPercent:0}%";
    public string CpuHeader => $"CPU USAGE ({CpuText})";
    public string RamHeader => $"RAM USAGE ({RamText})";
    public string PingText => PingMs >= 0 ? $"{PingMs} ms" : "\u2014";
    public Brush PingBrush => PingMs >= 0 && PingMs < 80 ? Green : PingMs >= 0 ? Frozen("#FBBF24") : Muted;

    public int MenuDelayValue
    {
        get => _menuDelayValue;
        set
        {
            if (!Set(ref _menuDelayValue, value)) return;
            OnPropertyChanged(nameof(MenuDelayText));
        }
    }

    public string MenuDelayText => $"{MenuDelayValue} ms";

    public bool RunAtStartup
    {
        get => _runAtStartup;
        set
        {
            if (!Set(ref _runAtStartup, value)) return;
            try
            {
                StartupService.SetEnabled(value);
                _settings.Current.RunAtStartup = value;
                _settings.Save();
                SetFooter(value ? "DS Tweaks will start with Windows." : "Start with Windows disabled.", false);
            }
            catch (Exception ex)
            {
                SetFooter(ex.Message, true);
            }
        }
    }

    public string AccentHex
    {
        get => _accentHex;
        private set
        {
            if (!Set(ref _accentHex, value)) return;
            OnPropertyChanged(nameof(AccentBrush));
        }
    }

    public Brush AccentBrush => Frozen(AccentHex);

    public string FooterStatus
    {
        get => _footerStatus;
        private set => Set(ref _footerStatus, value);
    }

    public bool FooterIsError
    {
        get => _footerIsError;
        private set
        {
            if (!Set(ref _footerIsError, value)) return;
            OnPropertyChanged(nameof(FooterBrush));
        }
    }

    public Brush FooterBrush => FooterIsError ? Red : Green;

    public string UpdateStatus
    {
        get => _updateStatus;
        private set => Set(ref _updateStatus, value);
    }

    public bool UpdateAvailable
    {
        get => _updateAvailable;
        private set => Set(ref _updateAvailable, value);
    }

    public string UpdateUrl
    {
        get => _updateUrl;
        private set => Set(ref _updateUrl, value);
    }

    public bool HasBackup
    {
        get => _hasBackup;
        private set
        {
            if (!Set(ref _hasBackup, value)) return;
            OnPropertyChanged(nameof(BackupText));
        }
    }

    public string BackupText => HasBackup ? "Revert available" : "No backups";

    public bool IsTimeConsumerBusy
    {
        get => _isTimeConsumerBusy;
        private set => Set(ref _isTimeConsumerBusy, value);
    }

    public void ApplySample(MonitorSample sample)
    {
        CpuPercent = sample.CpuPercent;
        RamPercent = sample.RamPercent;
        PingMs = sample.PingMs;

        CpuHistory.Add(sample.CpuPercent);
        RamHistory.Add(sample.RamPercent);
        while (CpuHistory.Count > 40) CpuHistory.RemoveAt(0);
        while (RamHistory.Count > 40) RamHistory.RemoveAt(0);
    }

    public void ApplySavedAccent() => ApplyAccent(_accentHex);

    private void LoadTweaks()
    {
        foreach (var definition in TweakCatalog.Build())
        {
            var item = new TweakItem
            {
                Definition = definition,
                IsOn = _tweaks.Detect(definition)
            };

            AllTweaks.Add(item);
            switch (definition.Category)
            {
                case "Gaming":
                    GamingTweaks.Add(item);
                    break;
                case "Network":
                    NetworkTweaks.Add(item);
                    break;
                case "Utilities":
                    UtilityTweaks.Add(item);
                    break;
                default:
                    SystemTweaks.Add(item);
                    break;
            }
        }
    }

    private async Task ToggleTweakAsync(object? parameter)
    {
        if (parameter is not TweakItem item || item.IsBusy) return;

        item.IsBusy = true;
        item.LastResult = null;
        var target = !item.IsOn;
        await _operationGate.WaitAsync();
        try
        {
            var result = await Task.Run(() => _tweaks.Set(item, target));
            item.IsOn = _tweaks.Detect(item.Definition);
            item.LastResult = result.Message;
            SetFooter(result.Message, !result.Success);
            HasBackup = _tweaks.HasBackups;
            OnPropertyChanged(nameof(ActiveTweaksText));
        }
        catch (Exception ex)
        {
            SetFooter(ex.Message, true);
            item.LastResult = ex.Message;
        }
        finally
        {
            item.IsBusy = false;
            _operationGate.Release();
        }
    }

    private async Task RunActionAsync(object? parameter)
    {
        if (parameter is not TweakItem item || item.IsBusy) return;

        item.IsBusy = true;
        item.LastResult = null;
        await _operationGate.WaitAsync();
        try
        {
            IsTimeConsumerBusy = true;
            var result = await Task.Run(() => _tweaks.RunAction(item));
            item.LastResult = result.Message;
            SetFooter(result.Message, !result.Success);
        }
        catch (Exception ex)
        {
            item.LastResult = ex.Message;
            SetFooter(ex.Message, true);
        }
        finally
        {
            IsTimeConsumerBusy = false;
            item.IsBusy = false;
            _operationGate.Release();
        }
    }

    private async Task RevertAllAsync()
    {
        if (!_tweaks.HasBackups)
        {
            SetFooter("There are no backed-up changes to revert.", false);
            return;
        }

        var answer = MessageBox.Show(
            "Restore every backed-up setting to its previous value?",
            "Revert all",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;

        await _operationGate.WaitAsync();
        try
        {
            IsTimeConsumerBusy = true;
            var result = await Task.Run(_tweaks.RevertAll);
            foreach (var item in AllTweaks)
            {
                item.IsOn = _tweaks.Detect(item.Definition);
                item.LastResult = null;
            }
            HasBackup = _tweaks.HasBackups;
            OnPropertyChanged(nameof(ActiveTweaksText));
            SetFooter(result.Message, !result.Success);
        }
        catch (Exception ex)
        {
            SetFooter(ex.Message, true);
        }
        finally
        {
            IsTimeConsumerBusy = false;
            _operationGate.Release();
        }
    }

    private async Task OptimizeNowAsync()
    {
        var toggles = AllTweaks.Where(t => !t.IsActionOnly).ToList();
        if (toggles.Count == 0) return;

        var answer = MessageBox.Show(
            $"Enable all {toggles.Count} tweaks?\n\nEvery original value is backed up first, and Revert all can undo them.",
            "Optimize Now",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;

        await _operationGate.WaitAsync();
        try
        {
            IsOptimizing = true;
            var applied = 0;
            var failed = 0;
            var index = 0;

            foreach (var item in toggles)
            {
                index++;
                item.IsBusy = true;
                SetFooter($"Optimizing {index}/{toggles.Count}: {item.Title}", false);
                try
                {
                    var result = await Task.Run(() => _tweaks.Set(item, true));
                    item.IsOn = _tweaks.Detect(item.Definition);
                    item.LastResult = result.Message;
                    if (result.Success) applied++;
                    else failed++;
                }
                catch (Exception ex)
                {
                    failed++;
                    item.LastResult = ex.Message;
                }
                finally
                {
                    item.IsBusy = false;
                }

                HasBackup = _tweaks.HasBackups;
                OnPropertyChanged(nameof(ActiveTweaksText));
            }

            var dns = AllTweaks.FirstOrDefault(t => t.Id == "dns");
            if (dns is not null)
            {
                try
                {
                    await Task.Run(() => _tweaks.RunAction(dns));
                }
                catch
                {
                    // DNS flushing is a best-effort extra during a bulk optimization.
                }
            }

            SetFooter($"Optimize complete: {applied} applied, {failed} failed.", failed > 0);
            MessageBox.Show(
                $"Optimize Now finished.\n\nApplied: {applied}\nFailed: {failed}\n\nA restart may be required for some changes.",
                "DS Tweaks",
                MessageBoxButton.OK,
                failed > 0 ? MessageBoxImage.Warning : MessageBoxImage.Information);
        }
        finally
        {
            IsOptimizing = false;
            _operationGate.Release();
        }
    }

    private void LoadGameProcesses()
    {
        try
        {
            var selectedPath = _selectedGameProcess?.ExePath;
            GameProcesses.Clear();
            foreach (var process in GameOptimizerService.GetProcesses())
                GameProcesses.Add(process);

            var fortnite = GameProcesses.FirstOrDefault(p =>
                p.Name.Contains("Fortnite", StringComparison.OrdinalIgnoreCase));
            var previous = selectedPath is null
                ? null
                : GameProcesses.FirstOrDefault(p => string.Equals(p.ExePath, selectedPath, StringComparison.OrdinalIgnoreCase));

            SelectedGameProcess = previous ?? fortnite;
        }
        catch (Exception ex)
        {
            GameProfileStatus = "Could not read the process list: " + ex.Message;
        }
    }

    private void LoadGameProfileState()
    {
        if (_selectedGameProcess is null)
        {
            GameCpuHigh = false;
            GameGpuHigh = false;
            GameProfileStatus = "Launch the game, then press Refresh.";
            return;
        }

        GameCpuHigh = _tweaks.IsGameCpuHigh(_selectedGameProcess.ExePath);
        GameGpuHigh = _tweaks.IsGameGpuHigh(_selectedGameProcess.ExePath);
        GameProfileStatus = $"Profile for {_selectedGameProcess.Name}.";
    }

    private async Task ApplyGameOptimizerAsync()
    {
        if (_selectedGameProcess is null)
        {
            SetFooter("Select a running game first.", true);
            return;
        }

        await _operationGate.WaitAsync();
        try
        {
            IsTimeConsumerBusy = true;
            var selected = _selectedGameProcess;
            var result = await Task.Run(() =>
                _tweaks.ApplyGameProfile(selected.ExePath, GameCpuHigh, GameGpuHigh, selected.Pid));

            LoadGameProfileState();
            GameProfileStatus = result.Message;
            SetFooter(result.Message, !result.Success);
            HasBackup = _tweaks.HasBackups;
            OnPropertyChanged(nameof(ActiveTweaksText));
        }
        catch (Exception ex)
        {
            GameProfileStatus = ex.Message;
            SetFooter(ex.Message, true);
        }
        finally
        {
            IsTimeConsumerBusy = false;
            _operationGate.Release();
        }
    }

    private async Task ApplyMenuDelayAsync()
    {
        await _operationGate.WaitAsync();
        try
        {
            var value = MenuDelayValue;
            var result = await Task.Run(() => _tweaks.ApplyMenuDelay(value));
            SetFooter(result.Message, !result.Success);
            HasBackup = _tweaks.HasBackups;
        }
        finally
        {
            _operationGate.Release();
        }
    }

    private void SetAccent(object? parameter)
    {
        if (parameter is not AccentOption option) return;
        ApplyAccent(option.Hex);
        _settings.Current.Accent = option.Hex;
        _settings.Save();
        SetFooter($"Accent set to {option.Name}.", false);
    }

    private void ApplyAccent(string hex)
    {
        AccentHex = hex;
        var color = (Color)ColorConverter.ConvertFromString(hex);
        var soft = Blend(color, Colors.White, 0.35);
        var deep = Blend(color, Colors.Black, 0.22);
        var dim = Blend(color, Color.FromRgb(9, 9, 11), 0.76);

        Application.Current.Resources["AccentBrush"] = new SolidColorBrush(color);
        Application.Current.Resources["AccentSoftBrush"] = new SolidColorBrush(soft);
        Application.Current.Resources["AccentDeepBrush"] = new SolidColorBrush(deep);
        Application.Current.Resources["AccentDimBrush"] = new SolidColorBrush(dim);

        foreach (var option in Accents)
            option.IsSelected = string.Equals(option.Hex, hex, StringComparison.OrdinalIgnoreCase);
    }

    private static Color Blend(Color from, Color to, double amount)
    {
        var t = Math.Clamp(amount, 0, 1);
        return Color.FromRgb(
            (byte)Math.Round(from.R + (to.R - from.R) * t),
            (byte)Math.Round(from.G + (to.G - from.G) * t),
            (byte)Math.Round(from.B + (to.B - from.B) * t));
    }

    private async Task CheckUpdatesAsync()
    {
        UpdateStatus = "Checking for updates...";
        UpdateAvailable = false;
        try
        {
            var info = await UpdateService.GetLatestAsync();
            if (info is null)
            {
                UpdateStatus = "No published release found yet.";
                return;
            }

            UpdateUrl = info.Url;
            if (UpdateService.IsNewer(info.Tag, UpdateService.CurrentVersion))
            {
                UpdateAvailable = true;
                UpdateStatus = $"Update available: {info.Tag}" +
                    (string.IsNullOrWhiteSpace(info.Name) ? "" : $" \u2014 {info.Name}");
            }
            else
            {
                UpdateStatus = $"You are on the latest version (v{UpdateService.CurrentVersion}).";
            }
        }
        catch (Exception ex)
        {
            UpdateStatus = "Could not check for updates: " + ex.Message;
        }
    }

    private void OpenUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return;
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            SetFooter(ex.Message, true);
        }
    }

    private void OpenDataFolder()
    {
        try
        {
            Process.Start(new ProcessStartInfo(AppPaths.DataDir) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            SetFooter(ex.Message, true);
        }
    }

    private static int ParseMenuDelay(string value)
        => int.TryParse(value, out var parsed) ? Math.Clamp(parsed, 0, 400) : 400;

    private void SetFooter(string message, bool error)
    {
        FooterStatus = message;
        FooterIsError = error;
    }

    private void UpdatePageText()
    {
        (PageTitle, PageSubtitle) = SelectedTabIndex switch
        {
            0 => ("Welcome", "Your guide to a faster, cleaner Windows."),
            1 => ("System", "Core Windows behavior, privacy and visual performance."),
            2 => ("Gaming", "Game priority, GPU scheduling and input response."),
            3 => ("Network", "Reduce throttling and clear stale DNS state."),
            4 => ("Game Optimizer", "Give a running game high CPU and GPU priority."),
            5 => ("Utilities", "Maintenance actions and a clean rollback path."),
            _ => ("Settings", "Accent, startup behavior, updates and links.")
        };
        OnPropertyChanged(nameof(PageTitle));
        OnPropertyChanged(nameof(PageSubtitle));
    }

    private static SolidColorBrush Frozen(string hex)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        brush.Freeze();
        return brush;
    }
}
