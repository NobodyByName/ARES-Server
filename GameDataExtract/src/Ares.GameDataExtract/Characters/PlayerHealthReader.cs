using Ares.GameDataExtract.Enemies;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;

namespace Ares.GameDataExtract.Characters;

/// <summary>
/// Reads the health settings of the raider character class (<see cref="PlayerHealthDefinition"/>): its class default's
/// health component, and the one per-bone damage modifier component of its package. Values come from each component over
/// its archetypes, else <see cref="PlayerHealthDefaults"/>. A map member is stored as the entries that differ from the
/// archetype's map, so the bone maps merge entry by entry along the archetype chain, over the script's defaults; bone names
/// compare ignoring case, as names do.
/// </summary>
internal static class PlayerHealthReader
{
    private const string HealthComponentScript = "UHealthComponent";
    private const string BoneModifierScript = "UPerBoneModifierComponent";
    private const string HealthComponentName = "HealthComponent";
    private const string ArmorZonesMember = "BoneArmorMappingSetup";
    private const string ModifiersMember = "Modifiers";
    private const string DefaultModifierMember = "DefaultModifier";

    /// <summary>The health settings of the character class <paramref name="characterClass"/>.</summary>
    /// <exception cref="InvalidDataException">The class's components cannot be found or read.</exception>
    public static PlayerHealthDefinition Read(ItemSources sources, string characterClass)
    {
        ArcBlueprints blueprints = new(sources);
        ExportRef classExport = blueprints.Export(characterClass);
        ExportRef health = blueprints.Component(classExport, HealthComponentName)
            ?? throw new InvalidDataException($"{characterClass} has no {HealthComponentName}");
        ExportRef modifiers = BoneModifierComponent(sources, blueprints, classExport);
        PropertyBag healthValues = sources.Defaults.Resolve(health);
        PropertyBag defaultModifier = sources.Defaults.Resolve(modifiers).Get<PropertyBag?>(DefaultModifierMember, null) ?? EmptyBag();

        Dictionary<string, ArmorZone> zones = new(StringComparer.OrdinalIgnoreCase);
        foreach (PlayerBoneArmorZone zone in PlayerHealthDefaults.BoneArmorZones)
        {
            zones[zone.Bone] = zone.Zone;
        }

        Dictionary<string, (double DamageMultiplier, bool Critical)> bones = new(StringComparer.OrdinalIgnoreCase);
        MergeAlongChain(sources, blueprints, health, ArmorZonesMember, zones, ItemDefinitionReaders.Zone);
        MergeAlongChain(sources, blueprints, modifiers, ModifiersMember, bones, value => Modifier((PropertyBag)value));
        (double defaultMultiplier, bool defaultCritical) = Modifier(defaultModifier);
        return new PlayerHealthDefinition(
            characterClass,
            sources.Number(healthValues, HealthComponentScript, "MaxHealth", PlayerHealthDefaults.MaxHealth),
            sources.Number(healthValues, HealthComponentScript, "MaxDBNOHealth", PlayerHealthDefaults.MaxDbnoHealth),
            defaultMultiplier,
            defaultCritical,
            [.. bones.OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => new PlayerBoneModifier(pair.Key, pair.Value.DamageMultiplier, pair.Value.Critical))],
            [.. zones.OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => new PlayerBoneArmorZone(pair.Key, pair.Value))]);
    }

    /// <summary>
    /// Merges the map entries of <paramref name="stored"/> (a map member's value, keyed by name) into
    /// <paramref name="merged"/>: an entry replaces the value of the same name, else adds one.
    /// </summary>
    /// <exception cref="InvalidDataException">A key is not a name, or a value does not convert.</exception>
    internal static void Merge<T>(Dictionary<string, T> merged, IEnumerable<KeyValuePair<object, object>> stored, Func<object, T> value)
    {
        foreach ((object key, object entry) in stored)
        {
            merged[key as string ?? throw new InvalidDataException($"A bone map key is a {key.GetType().Name}, not a name")] = value(entry);
        }
    }

    /// <summary>The one component of the class's package whose class derives from the per-bone damage modifier script.</summary>
    private static ExportRef BoneModifierComponent(ItemSources sources, ArcBlueprints blueprints, ExportRef classExport)
    {
        CookedPackage package = classExport.Package;
        ExportRef[] found =
        [
            .. package.Exports
                .Select(export => new ExportRef(package, export))
                .Where(export => ScriptOf(sources, blueprints, export) is { } script && sources.Derives(script, BoneModifierScript)),
        ];
        return found.Length == 1 ? found[0] : throw new InvalidDataException($"{classExport.Path} has {found.Length} per-bone damage modifier components, expected one");
    }

    private static string? ScriptOf(ItemSources sources, ArcBlueprints blueprints, ExportRef export)
    {
        PackageObjectIndex type = export.Export.Class;
        return type.Kind switch
        {
            PackageObjectKind.ScriptImport => sources.Packages.ScriptPath(type) is { } path ? sources.Layouts.NameOf(path, "U") : null,
            PackageObjectKind.Export or PackageObjectKind.PackageImport => sources.Packages.Resolve(export.Package, type) is { } blueprint
                && blueprint.Export.Super.Kind != PackageObjectKind.Null
                ? sources.Layouts.NameOf(blueprints.ScriptClass(blueprint), "U")
                : null,
            _ => null,
        };
    }

    /// <summary>Merges the map <paramref name="member"/> of each object of <paramref name="target"/>'s archetype chain, farthest archetype first.</summary>
    private static void MergeAlongChain<T>(ItemSources sources, ArcBlueprints blueprints, ExportRef target, string member, Dictionary<string, T> merged, Func<object, T> value)
    {
        IReadOnlyList<ExportRef> chain = sources.Defaults.Archetypes(target);
        for (int i = chain.Count - 1; i >= 0; i--)
        {
            Merge(merged, blueprints.OwnScriptMembers(chain[i]).Get<KeyValuePair<object, object>[]>(member, []), value);
        }
    }

    private static (double DamageMultiplier, bool Critical) Modifier(PropertyBag values) => (
        values.Get<object?>("DamageMul", null) switch
        {
            null => PlayerHealthDefaults.DamageMultiplier,
            float number => number,
            double number => number,
            { } other => throw new InvalidDataException($"DamageMul holds a {other.GetType().Name}, not a number"),
        },
        values.Get("bIsCritical", PlayerHealthDefaults.Critical));

    private static PropertyBag EmptyBag() => new(new StructSchema(CookedPackage.NoneName, []), []);
}
