using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Replication;

namespace Ares.Raid.World.Players;

/// <summary>The attributes of a character that nothing but its skills changes.</summary>
public sealed partial class WorldState
{
    private static readonly AttributeDefault[] s_skillAttributes =
    [
        .. CharacterDefaults.AttributeSets[CharacterAttributeSetIndex].Defaults
            .Where(attribute => attribute.Name is PropertyNames.StaminaRechargeWeightBuffer or PropertyNames.DbnoBleedRateHealthPerSecond),
    ];

    // A creation leaves out the base value, which no skill changes, and the attributes the character's skills leave alone.
    private static void SetSkillAttributes(Dictionary<string, object?> values, CharacterSkills skills)
    {
        foreach (AttributeDefault attribute in s_skillAttributes)
        {
            float value = (float)skills.Attribute(attribute.Name, attribute.Value);
            if (!value.Equals((float)attribute.Value))
            {
                values[$"{attribute.Name}.{PropertyNames.CurrentValue}"] = value;
            }
        }
    }
}
