using Ares.Common.Game.Skills;
using Ares.Common.GameData;
using Ares.Raid.World.Movement;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Skills;

namespace Ares.Raid.World.Players;

/// <summary>
/// The skills a player brought into the raid and how they act on the character, as far as Raid acts on them
/// (<see cref="AppliedSkills"/>): the others are as if the player did not have them. A skill acts in the ways its game data
/// says:
/// <list type="bullet">
/// <item>its effect changes attributes: <see cref="Attribute"/>;</item>
/// <item>it has a value per level, which game code looks up by the skill's tag: <see cref="Value"/>;</item>
/// <item>it is on or off and grants tags, which game code and abilities check: <see cref="Has"/>.</item>
/// </list>
/// The skills do not change during the raid.
/// </summary>
public sealed class CharacterSkills
{
    // What a skill that is on or off gives for its tag.
    private const double SwitchedOn = 1;

    private readonly Dictionary<string, double> _values = new(StringComparer.Ordinal);
    private readonly AttributeModifiers _modifiers;

    /// <summary>Sets up the skills of a loadout.</summary>
    /// <param name="data">The game data: the skills and the graph state tags.</param>
    /// <param name="applied">The skills Raid acts on.</param>
    /// <param name="ranks">The unlocked skills.</param>
    /// <exception cref="WorldPreparationException">The game data does not have a skill, or not at that rank.</exception>
    public CharacterSkills(GameDataSet data, AppliedSkills applied, IReadOnlyList<SkillRank> ranks)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(applied);
        ArgumentNullException.ThrowIfNull(ranks);
        List<SkillEffect> effects = [];
        List<PendulumValue> node = [];
        Dictionary<int, ulong> graphTags = [];
        ulong switched = 0;
        foreach (SkillRank rank in ranks)
        {
            CharacterSkillDefinition skill = data.Skills.Find(rank.SkillAssetId) is { } found && rank.Rank <= found.MaxLevel
                ? found
                : throw new WorldPreparationException($"The game data has no skill {rank.SkillAssetId} of rank {rank.Rank}");
            if (!applied.Contains(skill) || data.Skills.Registry.IndexOf(skill) is not { } index)
            {
                continue;
            }

            double value = skill.ValueAt(rank.Rank) ?? SwitchedOn;
            foreach (string tag in AppliedSkills.TagsOf(skill))
            {
                _values[tag] = value;
                // The graph state tracks no tag of a skill with levels, and not that of every other one.
                if (!skill.IsLevelable && data.Movement.FindGraphTag(tag) is { } bit)
                {
                    graphTags[bit.Word] = graphTags.GetValueOrDefault(bit.Word) | bit.Mask;
                }
            }

            if (skill.IsLevelable)
            {
                node.Add(new PendulumIntegerValue(CharacterSkillState.FirstLevelField + index, (ulong)rank.Rank));
            }
            else
            {
                switched |= 1UL << index;
            }

            if (skill.Effect.Modifiers.Any(modifier => modifier.Attribute.Length > 0))
            {
                effects.Add(new SkillEffect(skill.Effect, [.. skill.Effect.Modifiers.Select(modifier => Magnitude(skill, modifier, value))]));
            }
        }

        Effects = effects;
        _modifiers = new AttributeModifiers(effects.SelectMany(effect => effect.Definition.Modifiers.Zip(effect.Magnitudes)));
        if (switched != 0)
        {
            node.Add(new PendulumIntegerValue(CharacterSkillState.SwitchedField, switched));
        }

        InFrames = node.Count == 0 ? null : new PawnSkills(node, [.. graphTags.Select(tags => (tags.Key, tags.Value))]);
    }

    /// <summary>The effects of the skills that change an attribute, which the player's client has among the character's active effects.</summary>
    public IReadOnlyList<SkillEffect> Effects { get; }

    /// <summary>The skills as the character's frames hold them, which stay the same all raid; null without skills.</summary>
    public PawnSkills? InFrames { get; }

    /// <summary>The value of the skill with <paramref name="tag"/> at its rank, 1 for one that is on or off; null when the player does not have it or Raid does not act on it.</summary>
    /// <param name="tag">The level tag of a skill with a value per level, or a tag one that is on or off grants.</param>
    public double? Value(string tag) => _values.TryGetValue(tag, out double value) ? value : null;

    /// <summary>Whether the player has a skill with <paramref name="tag"/> and Raid acts on it.</summary>
    /// <param name="tag">The tag (see <see cref="Value"/>).</param>
    public bool Has(string tag) => _values.ContainsKey(tag);

    /// <summary>The current value of <paramref name="attribute"/>, which has <paramref name="baseValue"/> without the skills.</summary>
    /// <param name="attribute">Name of a character attribute.</param>
    /// <param name="baseValue">The attribute's base value.</param>
    public double Attribute(string attribute, double baseValue) => _modifiers.Current(attribute, baseValue);

    private static double Magnitude(CharacterSkillDefinition skill, GameplayEffectModifier modifier, double value) => modifier.MagnitudeKind switch
    {
        GameplayMagnitudeKind.SetByCaller => value,
        GameplayMagnitudeKind.ScalableFloat => modifier.Coefficient,
        GameplayMagnitudeKind.AttributeBased or GameplayMagnitudeKind.CustomCalculationClass => throw new WorldPreparationException(
            $"Skill {skill.Name} changes {modifier.Attribute} by a magnitude of kind {modifier.MagnitudeKind}, which skills do not support"),
        _ => throw new ArgumentOutOfRangeException(nameof(modifier), modifier.MagnitudeKind, null),
    };
}

/// <summary>The effect of a skill that changes an attribute.</summary>
/// <param name="Definition">The effect.</param>
/// <param name="Magnitudes">The magnitude of each of its modifiers at the skill's rank.</param>
public sealed record SkillEffect(GameplayEffectDefinition Definition, IReadOnlyList<double> Magnitudes);
