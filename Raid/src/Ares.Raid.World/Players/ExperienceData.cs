using System.Collections.Frozen;
using Ares.Common.Game.Experience;
using Ares.Common.GameData;
using Ares.Structs.Game;
using Ares.Structs.Game.Experience;

namespace Ares.Raid.World.Players;

/// <summary>The experience rules of the ARES content with the assets clients know experience by.</summary>
public sealed class ExperienceData
{
    private static readonly FrozenDictionary<ExperienceCategory, string> s_names = new Dictionary<ExperienceCategory, string>
    {
        [ExperienceCategory.DamageArc] = GameNames.Experience.DamageArc,
        [ExperienceCategory.DamageRaider] = GameNames.Experience.DamageRaider,
        [ExperienceCategory.Explore] = GameNames.Experience.Explore,
        [ExperienceCategory.Extract] = GameNames.Experience.Extract,
        [ExperienceCategory.KillArc] = GameNames.Experience.KillArc,
        [ExperienceCategory.KillAssistArc] = GameNames.Experience.KillAssistArc,
        [ExperienceCategory.KillAssistRaider] = GameNames.Experience.KillAssistRaider,
        [ExperienceCategory.KillRaider] = GameNames.Experience.KillRaider,
        [ExperienceCategory.QuestObjective] = GameNames.Experience.QuestObjective,
        [ExperienceCategory.Scavenge] = GameNames.Experience.Scavenge,
        [ExperienceCategory.TimeOnSurface] = GameNames.Experience.TimeOnSurface,
    }.ToFrozenDictionary();

    private readonly FrozenDictionary<ExperienceCategory, long> _categoryIds;

    /// <summary>Joins the rules to the game data's experience assets.</summary>
    /// <param name="assets">The experience item and categories of the game data.</param>
    /// <param name="rules">The experience rules of the ARES content.</param>
    /// <exception cref="GameDataException">The game data lacks a category.</exception>
    public ExperienceData(ExperienceAssets assets, ExperienceRules rules)
    {
        ArgumentNullException.ThrowIfNull(assets);
        Rules = rules ?? throw new ArgumentNullException(nameof(rules));
        ItemAssetId = assets.ItemAssetId;
        _categoryIds = s_names.ToFrozenDictionary(pair => pair.Key, pair => assets.Categories.FirstOrDefault(category => category.Name == pair.Value)?.AssetId
            ?? throw new GameDataException($"The game data has no experience category {pair.Value}. Run the ARES-GameDataExtract of this ARES version again."));
    }

    /// <summary>The experience rules.</summary>
    public ExperienceRules Rules { get; }

    /// <summary>Asset id of the item whose owned amount is a player's total experience.</summary>
    public long ItemAssetId { get; }

    /// <summary>The asset id clients know a category by.</summary>
    /// <param name="category">The category.</param>
    /// <returns>Its asset id.</returns>
    public long CategoryId(ExperienceCategory category) => _categoryIds[category];
}
