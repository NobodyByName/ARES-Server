using System.Collections.Immutable;

namespace Ares.Structs.Game.Skills;

/// <summary>
/// The numbering of the character skills on the wire (<c>UCharacterSkillRegistry</c>): a raider's skill state names each
/// skill by its index here, and both ends build the list from their own game data. The skills are taken in the order of
/// their asset names, case ignored; the ones of the first skill tree are left out while the client uses the revamped tree.
/// Skills with a value per level and skills that are on or off are numbered apart, each from 0.
/// </summary>
public sealed class CharacterSkillRegistry
{
    /// <summary>The most skills of either kind the skill state has room for.</summary>
    public const int Capacity = 64;

    private readonly Dictionary<long, int> _levelable;
    private readonly Dictionary<long, int> _switched;

    /// <summary>Numbers <paramref name="skills"/> (in any order) as a client that uses the revamped skill tree does.</summary>
    /// <exception cref="ArgumentException">There are more than <see cref="Capacity"/> skills of a kind, or two share a name or an asset id.</exception>
    public CharacterSkillRegistry(IEnumerable<CharacterSkillDefinition> skills)
    {
        ArgumentNullException.ThrowIfNull(skills);
        ImmutableArray<CharacterSkillDefinition> ordered =
        [
            .. skills.Where(skill => skill.TreeVersion != CharacterSkillAssets.FirstTreeVersion)
                .OrderBy(skill => skill.Name, Comparer<string>.Create(CompareNames)),
        ];
        Levelable = [.. ordered.Where(skill => skill.IsLevelable)];
        Switched = [.. ordered.Where(skill => !skill.IsLevelable)];
        if (Levelable.Length > Capacity || Switched.Length > Capacity)
        {
            throw new ArgumentException($"The skill state has room for {Capacity} skills of a kind, not {Levelable.Length} with levels and {Switched.Length} without", nameof(skills));
        }

        if (ordered.Zip(ordered.Skip(1)).Any(pair => CompareNames(pair.First.Name, pair.Second.Name) == 0))
        {
            throw new ArgumentException("Two skills share a name", nameof(skills));
        }

        _levelable = Indices(Levelable);
        _switched = Indices(Switched);
    }

    /// <summary>The skills with a value per level, by their index in the skill state's levels.</summary>
    public ImmutableArray<CharacterSkillDefinition> Levelable { get; }

    /// <summary>The skills that are on or off, by their bit in the skill state's mask.</summary>
    public ImmutableArray<CharacterSkillDefinition> Switched { get; }

    /// <summary>The index of a skill in <see cref="Levelable"/> or, for a skill that is on or off, in <see cref="Switched"/>; null for a skill the client does not number.</summary>
    /// <param name="skill">The skill.</param>
    public int? IndexOf(CharacterSkillDefinition skill)
    {
        ArgumentNullException.ThrowIfNull(skill);
        return (skill.IsLevelable ? _levelable : _switched).TryGetValue(skill.AssetId, out int index) ? index : null;
    }

    private static Dictionary<long, int> Indices(ImmutableArray<CharacterSkillDefinition> skills) =>
        skills.Select((skill, index) => (skill.AssetId, index)).ToDictionary(entry => entry.AssetId, entry => entry.index);

    // The engine folds both strings to lower case and compares the characters. Folding to upper case instead, as
    // StringComparer.OrdinalIgnoreCase does, would put '_' after the letters instead of before them.
    private static int CompareNames(string left, string right)
    {
        int shared = Math.Min(left.Length, right.Length);
        for (int index = 0; index < shared; index++)
        {
            int order = char.ToLowerInvariant(left[index]) - char.ToLowerInvariant(right[index]);
            if (order != 0)
            {
                return order;
            }
        }

        return left.Length - right.Length;
    }
}
