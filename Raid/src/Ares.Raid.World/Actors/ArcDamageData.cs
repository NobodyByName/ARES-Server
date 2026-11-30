using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.World.Actors;

/// <summary>
/// What ARCs need to take damage: the damage rules of the ARES content, each ARC's damage model from the game data and
/// the firearms' damage values by the firearm's technical name. Built once at startup; every raid reads it.
/// </summary>
public sealed class ArcDamageData
{
    private readonly IReadOnlyDictionary<ArcClass, ArcDamageModel> _models;
    private readonly IReadOnlyDictionary<string, FirearmDefinition> _firearms;

    /// <summary>Takes the damage values as given.</summary>
    /// <param name="rules">The damage rules, with a profile for each ARC of <paramref name="models"/>.</param>
    /// <param name="models">The damage model of each ARC that takes damage.</param>
    /// <param name="firearms">The firearms' damage values by technical name.</param>
    public ArcDamageData(ArcDamageRules rules, IReadOnlyDictionary<ArcClass, ArcDamageModel> models, IReadOnlyDictionary<string, FirearmDefinition> firearms)
    {
        Rules = rules ?? throw new ArgumentNullException(nameof(rules));
        _models = models ?? throw new ArgumentNullException(nameof(models));
        _firearms = firearms ?? throw new ArgumentNullException(nameof(firearms));
    }

    /// <summary>Reads the models of every ARC the servers spawn and every firearm item from loaded game data.</summary>
    /// <param name="data">The game data.</param>
    /// <param name="rules">The damage rules of the ARES content.</param>
    /// <returns>The damage data.</returns>
    /// <exception cref="GameDataException">The game data has no damage model for an ARC the servers spawn.</exception>
    public static ArcDamageData From(GameDataSet data, ArcDamageRules rules)
    {
        ArgumentNullException.ThrowIfNull(data);
        Dictionary<ArcClass, ArcDamageModel> models = [];
        foreach (ArcClass arc in Arcs.All)
        {
            models[arc] = data.ArcDamage.ByClass.GetValueOrDefault(arc.Class.Class)
                ?? throw new GameDataException($"The game data has no damage model for {arc.Class.Class}. Run the ARES-GameDataExtract of this ARES version again.");
        }

        Dictionary<string, FirearmDefinition> firearms = new(StringComparer.Ordinal);
        foreach (ItemDefinition item in data.Items.ByTechnicalName.Values)
        {
            if (data.Items.FirearmsByClass.TryGetValue(item.ItemClass, out FirearmDefinition? firearm))
            {
                firearms[item.TechnicalName] = firearm;
            }
        }

        return new ArcDamageData(rules, models, firearms);
    }

    /// <summary>The damage rules.</summary>
    public ArcDamageRules Rules { get; }

    /// <summary>An ARC's damage model.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>Its model, or null when it takes no damage.</returns>
    public ArcDamageModel? Model(ArcClass arc) => _models.GetValueOrDefault(arc);

    /// <summary>An ARC's collision damage and self-destruct times.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>Its profile, or null when the rules have none for it.</returns>
    public ArcDamageProfile? Profile(ArcClass arc) => Rules.Arcs.GetValueOrDefault(arc);

    /// <summary>A firearm's damage values.</summary>
    /// <param name="technicalName">The firearm's technical name, or null for none.</param>
    /// <returns>Its values, or null when it is not a firearm.</returns>
    public FirearmDefinition? Firearm(string? technicalName) => technicalName is null ? null : _firearms.GetValueOrDefault(technicalName);
}
