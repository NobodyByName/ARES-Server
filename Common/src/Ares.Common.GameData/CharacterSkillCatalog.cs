using System.Collections.Immutable;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Skills;

namespace Ares.Common.GameData;

/// <summary>
/// The character skills (<see cref="GameTables.CharacterSkills"/>), checked: distinct non-zero asset ids, a highest level
/// of at least 1, an effect that lasts until removed, and a finite value for every level of a levelable skill.
/// </summary>
public sealed class CharacterSkillCatalog
{
    private readonly Dictionary<long, CharacterSkillDefinition> _byAssetId;
    private readonly Dictionary<string, CharacterSkillDefinition> _byName;

    internal CharacterSkillCatalog(GameDataContent content)
    {
        All = [.. content.CharacterSkills];
        if (!All.All(Valid))
        {
            throw Invalid("skills with a name, a non-zero asset id, a highest level of at least 1, an infinite effect and a value for each level of a levelable skill");
        }

        _byAssetId = GameDataIndex.Unique(All.Select(skill => (skill.AssetId, skill)), "character skill of asset id");
        _byName = All.DistinctBy(skill => skill.Name).ToDictionary(skill => skill.Name, StringComparer.Ordinal);
        try
        {
            Registry = new CharacterSkillRegistry(All);
        }
        catch (ArgumentException exception)
        {
            throw Invalid($"skills the skill state can number: {exception.Message}");
        }
    }

    /// <summary>Every skill, in table order.</summary>
    public ImmutableArray<CharacterSkillDefinition> All { get; }

    /// <summary>The skills' numbers on the wire.</summary>
    public CharacterSkillRegistry Registry { get; }

    /// <summary>The skill with asset id <paramref name="assetId"/>, or null when there is none.</summary>
    public CharacterSkillDefinition? Find(long assetId) => _byAssetId.GetValueOrDefault(assetId);

    /// <summary>The first skill with asset name <paramref name="name"/>, or null when there is none.</summary>
    public CharacterSkillDefinition? Find(string name) => _byName.GetValueOrDefault(name);

    private static bool Valid(CharacterSkillDefinition skill) =>
        skill is { Name.Length: > 0, AssetId: not 0, MaxLevel: >= 1, Effect.DurationPolicy: GameplayEffectDurationPolicy.Infinite } && Enum.IsDefined(skill.Category)
        && (skill.IsLevelable ? skill.LevelValues.Count >= skill.MaxLevel && skill.LevelValues.All(double.IsFinite) : skill.LevelValues.Count == 0);

    private static GameDataException Invalid(string needs) =>
        new($"Game data table {GameTables.CharacterSkills} needs {needs}. Run the ARES-GameDataExtract of this ARES version again.");
}
