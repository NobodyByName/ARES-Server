namespace Ares.Common.Game.Raids;

/// <summary>
/// The operator's choices for the ARCs of the Hidden Bunker: those that come for whoever uses its devices, and those that hear them (<c>hidden-bunker.json</c>).
/// </summary>
/// <param name="Waves">How the ARCs that come arrive.</param>
/// <param name="DownloadNoise">Whether ARCs hear a download.</param>
public sealed record HiddenBunkerRules(ArcWaveRules Waves, bool DownloadNoise);
