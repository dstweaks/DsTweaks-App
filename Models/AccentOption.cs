using System.Windows.Media;

namespace DsTweaksNative.Models;

public sealed class AccentOption : ObservableObject
{
    private bool _isSelected;

    public required string Name { get; init; }
    public required string Hex { get; init; }
    public SolidColorBrush Brush => new((Color)ColorConverter.ConvertFromString(Hex));

    public bool IsSelected
    {
        get => _isSelected;
        set => Set(ref _isSelected, value);
    }
}
