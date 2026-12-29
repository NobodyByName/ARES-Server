namespace Ares.Common.Game.Raids;

/// <summary>The operator's choices for the bridges that raiders move with levers (<c>bridges.json</c>). The game files hold where they are, how they start and how fast they move.</summary>
/// <param name="CanBeRaised">Whether a lever raises a bridge again that lies flat; otherwise its levers have done their work once it does.</param>
/// <param name="LeverSeconds">Seconds a lever stays down after somebody pulled it; it can be pulled again after that.</param>
public sealed record BridgeRules(bool CanBeRaised, double LeverSeconds);
