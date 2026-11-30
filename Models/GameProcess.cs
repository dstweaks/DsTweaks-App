namespace DsTweaksNative.Models;

public sealed class GameProcess
{
    public required int Pid { get; init; }
    public required string Name { get; init; }
    public required string Title { get; init; }
    public required string ExePath { get; init; }
    public string Display => $"{Name} ({Pid})";
}
