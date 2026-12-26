namespace Ares.Common.Game.Raids;

/// <summary>The operator's choices for the flash freezes of Pendola Pass (<c>flash-freezes.json</c>). The game files hold their times and what they do.</summary>
/// <param name="Enabled">Whether raids have them.</param>
/// <param name="WarningSeconds">Seconds before one comes that the shelters in its area open.</param>
public sealed record FlashFreezeRules(bool Enabled, double WarningSeconds);
