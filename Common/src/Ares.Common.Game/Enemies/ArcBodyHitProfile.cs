namespace Ares.Common.Game.Enemies;

/// <summary>
/// That a walking ARC hurts and pushes players its body or its legs run into, from its file in the ARES content (how much
/// comes from the game data, <see cref="Ares.Common.GameData.ArcBodyHit"/>).
/// </summary>
/// <param name="TouchDistance">How near a player counts as touched, in centimetres.</param>
public sealed record ArcBodyHitProfile(double TouchDistance);
