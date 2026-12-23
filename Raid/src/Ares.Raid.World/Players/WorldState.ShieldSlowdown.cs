using Ares.Raid.World.Movement;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>A character slowed by its shield as its own client sees it: the two speed attributes the shield lowers.</summary>
public sealed partial class WorldState
{
    /// <summary>
    /// The current values of the character's <c>RunSpeedModifier</c> and <c>SprintSpeedModifier</c> attributes, which only a
    /// shield's effects change; their base values stay as the client has them.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="shield">What the shield does.</param>
    /// <returns>The attribute set's content.</returns>
    public StableSubobjectContent ShieldSpeedContent(WorldPlayer player, ShieldSlowdown shield)
    {
        ArgumentNullException.ThrowIfNull(player);
        SpeedAttributes speeds = shield.Slow(SpeedAttributes.Default);
        Dictionary<string, object?> values = new()
        {
            [$"{PropertyNames.RunSpeedModifier}.{PropertyNames.CurrentValue}"] = speeds.Run,
            [$"{PropertyNames.SprintSpeedModifier}.{PropertyNames.CurrentValue}"] = speeds.Sprint,
        };
        return new StableSubobjectContent(player.AttributeSets[CharacterAttributeSetIndex], Replication.Encode(ClassPaths.PioneerCharacterAttributeSet, values, Objects([])));
    }
}
