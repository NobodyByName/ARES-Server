using Ares.GameDataExtract.Enemies.Abilities;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Registry;
using Ares.Structs.Game.Enemies;

namespace Ares.GameDataExtract.Enemies;

/// <summary>
/// The balancing entries of the ARC classes: the balancing data assets of the asset registry, by entry name. An ARC class's
/// entry is the one named after the class (its name without the <c>_C</c> suffix).
/// </summary>
internal sealed class ArcBalancing
{
    private const string BalancingEntryClass = "/Script/Angelscript.BalancingEntryDataAsset";

    private readonly ItemSources _sources;
    private readonly Lazy<Dictionary<string, PropertyBag>> _entries;

    /// <summary>The balancing entries of <paramref name="sources"/>, read on first use.</summary>
    public ArcBalancing(ItemSources sources)
    {
        _sources = sources;
        _entries = new Lazy<Dictionary<string, PropertyBag>>(Read);
    }

    /// <summary>The balancing entry of the ARC class <paramref name="arcClass"/>.</summary>
    /// <exception cref="InvalidDataException">No balancing entry is named after the class, or two share a name.</exception>
    public PropertyBag Entry(string arcClass)
    {
        string className = arcClass[(arcClass.LastIndexOf('.') + 1)..];
        string entryName = className.EndsWith("_C", StringComparison.Ordinal) ? className[..^2] : className;
        return _entries.Value.GetValueOrDefault(entryName) ?? throw new InvalidDataException($"{arcClass}: no balancing entry is named {entryName}");
    }

    /// <summary>The damage the parts of a capability have themselves.</summary>
    /// <param name="capability">The capability.</param>
    /// <param name="model">The damage model of its ARC.</param>
    /// <returns>The damage.</returns>
    /// <exception cref="UnsupportedCapabilityException">Its parts have more than one.</exception>
    public ArcAttackDamage Damage(ArcCapability capability, ArcDamageModel model) => TraceProjectileReader.AttackDamage(
        [.. capability.PartIds.Select(part => model.Parts[part].Tags)], TraceProjectileReader.DamageSections(Entry(capability.ArcClass)));

    private Dictionary<string, PropertyBag> Read()
    {
        Dictionary<string, PropertyBag> entries = new(StringComparer.Ordinal);
        foreach (RegistryAsset asset in _sources.AssetsOf(BalancingEntryClass))
        {
            PropertyBag values = _sources.ReadAsset(asset);
            if (values.Get<string?>("EntryName", null) is { } name && !entries.TryAdd(name, values))
            {
                throw new InvalidDataException($"Two balancing assets have the entry name {name}");
            }
        }

        return entries;
    }
}
