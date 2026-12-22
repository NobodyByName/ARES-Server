using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>A character's electric shock as clients see it: the speed attribute its slow replaces.</summary>
public sealed partial class WorldState
{
    /// <summary>
    /// The current value of the character's <c>MaxSpeedModifier</c> attribute, which its effects change; its base value stays
    /// as the client has it.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="slowed">Whether an electric shock slows the character.</param>
    /// <returns>The attribute set's content.</returns>
    public StableSubobjectContent MaxSpeedContent(WorldPlayer player, bool slowed)
    {
        ArgumentNullException.ThrowIfNull(player);
        Dictionary<string, object?> values = [];
        SetMaxSpeed(values, slowed);
        return new StableSubobjectContent(player.AttributeSets[CharacterAttributeSetIndex], Replication.Encode(ClassPaths.PioneerCharacterAttributeSet, values, Objects([])));
    }

    private static void SetMaxSpeed(Dictionary<string, object?> values, bool slowed) =>
        values[$"{PropertyNames.MaxSpeedModifier}.{PropertyNames.CurrentValue}"] =
            slowed ? ElectrifiedEffects.SlowMaxSpeedModifier : MovementModifierParameters.StartingMaxSpeedModifier;
}
