using System.Windows.Media;

namespace DsTweaksNative.Models;

public sealed class TweakItem : ObservableObject
{
    private static readonly SolidColorBrush Green = Make("#4ADE80");
    private static readonly SolidColorBrush GreenBg = Make("#0F2A1A");
    private static readonly SolidColorBrush Muted = Make("#8A8A94");
    private static readonly SolidColorBrush MutedBg = Make("#16161A");
    private static readonly SolidColorBrush Amber = Make("#FBBF24");
    private static readonly SolidColorBrush AmberBg = Make("#2A2110");
    private static readonly SolidColorBrush Red = Make("#F87171");
    private static readonly SolidColorBrush RedBg = Make("#2A1215");

    private bool _isOn;
    private bool _isBusy;
    private string? _lastResult;

    public required TweakDefinition Definition { get; init; }

    public string Id => Definition.Id;
    public string Title => Definition.Title;
    public string Description => Definition.Description;
    public bool IsActionOnly => Definition.IsActionOnly;
    public bool NeedsRestart => Definition.NeedsRestart;
    public string RestartHint => Definition.NeedsRestart ? "Restart required" : "";

    public bool IsOn
    {
        get => _isOn;
        set
        {
            if (!Set(ref _isOn, value)) return;
            NotifyState();
        }
    }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (!Set(ref _isBusy, value)) return;
            NotifyState();
        }
    }

    public string? LastResult
    {
        get => _lastResult;
        set
        {
            if (!Set(ref _lastResult, value)) return;
            OnPropertyChanged(nameof(HasResult));
            NotifyState();
        }
    }

    public bool HasResult => !string.IsNullOrWhiteSpace(LastResult);
    public bool CanClick => !IsBusy;

    public string StatusText
    {
        get
        {
            if (IsBusy) return "WORKING";
            if (IsActionOnly) return string.IsNullOrWhiteSpace(LastResult) ? "READY" : "DONE";
            return IsOn ? "ON" : "OFF";
        }
    }

    public Brush StatusBrush
    {
        get
        {
            if (IsBusy) return Amber;
            if (IsActionOnly) return string.IsNullOrWhiteSpace(LastResult) ? Muted : Green;
            return IsOn ? Green : Muted;
        }
    }

    public Brush StatusBackground
    {
        get
        {
            if (IsBusy) return AmberBg;
            if (IsActionOnly) return string.IsNullOrWhiteSpace(LastResult) ? MutedBg : GreenBg;
            return IsOn ? GreenBg : MutedBg;
        }
    }

    public string ActionLabel => IsActionOnly ? "Run" : IsOn ? "Revert" : "Apply";

    private void NotifyState()
    {
        OnPropertyChanged(nameof(StatusText));
        OnPropertyChanged(nameof(StatusBrush));
        OnPropertyChanged(nameof(StatusBackground));
        OnPropertyChanged(nameof(ActionLabel));
        OnPropertyChanged(nameof(CanClick));
        OnPropertyChanged(nameof(NeedsRestart));
        OnPropertyChanged(nameof(RestartHint));
    }

    private static SolidColorBrush Make(string hex)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        brush.Freeze();
        return brush;
    }
}
