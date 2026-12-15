namespace Kentico.Xperience.MiniProfiler.Sample.Models;

/// <summary>
/// Results of the queries the home page runs.
/// </summary>
public sealed record HomeViewModel(
    IReadOnlyList<string> UserNames,
    IReadOnlyList<string> LanguageNames,
    IReadOnlyList<string> ChannelNames);
