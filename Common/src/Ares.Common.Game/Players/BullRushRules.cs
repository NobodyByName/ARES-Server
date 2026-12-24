using Ares.Structs.Game.Physics;

namespace Ares.Common.Game.Players;

/// <summary>How hard a raider with the Bull Rush skill pushes what they run into.</summary>
/// <param name="Raider">The push of another raider.</param>
/// <param name="Arc">The push of an ARC, which like a bullet's depends on the ARC's own resistance.</param>
public sealed record BullRushRules(BullRushForce Raider, BullRushForce Arc);

/// <summary>The force of a rush.</summary>
/// <param name="Full">Of an ordinary one.</param>
/// <param name="Weak">Of one that took the last of the raider's stamina, or that began in the burst of a sprint.</param>
public sealed record BullRushForce(ForceMagnitude Full, ForceMagnitude Weak)
{
    /// <summary>The force of one rush.</summary>
    /// <param name="weak">Whether it is a weak one.</param>
    /// <returns>The force class.</returns>
    public ForceMagnitude Of(bool weak) => weak ? Weak : Full;
}
