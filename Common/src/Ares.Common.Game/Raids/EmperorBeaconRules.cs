namespace Ares.Common.Game.Raids;

/// <summary>The operator's choices for the Emperor Beacons and the panels they come from (<c>emperor-beacons.json</c>), which the game files do not hold.</summary>
/// <param name="CallSeconds">How long the ARCs an opening panel calls stay on their way to it.</param>
/// <param name="ShutsWhenEmptied">Whether a panel shuts as soon as it is empty and nobody is at it, instead of at the end of its time.</param>
/// <param name="DebrisHeight">How far above its beacon the debris of a drop comes from, in centimetres.</param>
public sealed record EmperorBeaconRules(double CallSeconds, bool ShutsWhenEmptied, double DebrisHeight);
