namespace Ares.Common.Game.Players;

/// <summary>What using the Grappling Hook costs.</summary>
/// <param name="DurabilityPerHook">
/// Durability lost for each hook that held on to something, once it is back in hand, as a fraction of the item's maximum durability. A throw that
/// catches nothing costs nothing.
/// </param>
public sealed record GrapplingHookRules(double DurabilityPerHook);
