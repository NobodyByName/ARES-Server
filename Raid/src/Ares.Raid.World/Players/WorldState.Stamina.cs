using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>A character's stamina as clients see it: its own client's stamina bar, and the same attributes on the other clients.</summary>
public sealed partial class WorldState
{
    /// <summary>The stamina and its recharge rate on an existing character attribute set.</summary>
    /// <param name="player">The player.</param>
    /// <param name="stamina">The values.</param>
    /// <param name="maximum">Whether the maximum goes along, which clients otherwise keep.</param>
    /// <returns>The attribute set's content.</returns>
    public StableSubobjectContent StaminaContent(WorldPlayer player, StaminaAttributes stamina, bool maximum)
    {
        ArgumentNullException.ThrowIfNull(player);
        Dictionary<string, object?> values = [];
        if (maximum)
        {
            SetAttribute(values, PropertyNames.MaxStamina, stamina.MaxStamina);
        }

        SetAttribute(values, PropertyNames.Stamina, stamina.Stamina);
        SetAttribute(values, PropertyNames.StaminaRechargeRate, stamina.RechargeRate);
        return new StableSubobjectContent(player.AttributeSets[CharacterAttributeSetIndex], Replication.Encode(ClassPaths.PioneerCharacterAttributeSet, values, Objects([])));
    }

    // The stamina values a created attribute set does not have by default.
    private static void SetCreatedStamina(Dictionary<string, object?> values, StaminaAttributes stamina)
    {
        StaminaAttributes initial = StaminaAttributes.Default;
        foreach ((string attribute, float value, float had) in ((string, float, float)[])
        [
            (PropertyNames.MaxStamina, stamina.MaxStamina, initial.MaxStamina),
            (PropertyNames.Stamina, stamina.Stamina, initial.Stamina),
            (PropertyNames.StaminaRechargeRate, stamina.RechargeRate, initial.RechargeRate),
        ])
        {
            if (!value.Equals(had))
            {
                SetAttribute(values, attribute, value);
            }
        }
    }
}
