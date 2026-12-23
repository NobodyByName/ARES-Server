namespace Ares.Common.Game.Raids;

/// <summary>
/// The operator's choices for the ARCs of the Hidden Bunker: those that come for whoever uses its devices, and those that hear them (<c>hidden-bunker.json</c>).
/// The game files hold their number, their groups and the time between them, but not how they arrive.
/// </summary>
/// <param name="Enabled">Whether they come at all.</param>
/// <param name="MinDelaySeconds">Fewest seconds an ARC's trail falls before it arrives, drawn for each.</param>
/// <param name="MaxDelaySeconds">Most seconds it does.</param>
/// <param name="Spacing">Distance between the places the ARCs of a wave arrive at, in centimetres.</param>
/// <param name="Height">Height above the ground at which flying ones arrive, in centimetres.</param>
/// <param name="Awareness">Awareness of the player they arrive with.</param>
/// <param name="RoamRadius">How far around the device they roam once they calm down, in centimetres.</param>
/// <param name="DownloadNoise">Whether ARCs hear a download.</param>
public sealed record HiddenBunkerRules(bool Enabled, double MinDelaySeconds, double MaxDelaySeconds, double Spacing, double Height, double Awareness, double RoamRadius,
    bool DownloadNoise);
