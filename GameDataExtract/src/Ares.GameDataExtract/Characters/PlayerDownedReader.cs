using System.Collections.Immutable;
using Ares.GameDataExtract.Enemies;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;

namespace Ares.GameDataExtract.Characters;

/// <summary>
/// Reads what the raider character class defines about being downed and dying (<see cref="PlayerDownedDefinition"/>):
/// its health component's revive time and bleed effects, its class default's downed status, bleed block and revive
/// settings, its inventory component's item transform tables for a death and an extraction, and which items are destroyed
/// with their owner.
/// Values come from each object over its archetypes, else <see cref="PlayerDownedDefaults"/>.
/// </summary>
internal static class PlayerDownedReader
{
    private const string HealthComponentScript = "UHealthComponent";
    private const string CharacterScript = "APioneerPlayerCharacter";
    private const string InventoryComponentScript = "UInventoryComponent";
    private const string ItemBaseScript = "UItemBase";
    private const string TransformScript = "FItemTransformData";
    private const string HealthComponentName = "HealthComponent";
    private const string InventoryComponentName = "InventoryComponent";
    private const string DeathTableMember = "DeathItemTransmutationTableDataAsset";
    private const string ExtractionTableMember = "PostSessionItemTransformTableDataAsset";
    private const string DestroyWhenOwnerDeadMember = "bDestroyWhenOwnerDead";

    /// <summary>The downed and death settings of the character class <paramref name="characterClass"/>.</summary>
    /// <param name="sources">The install readers.</param>
    /// <param name="characterClass">Class path of the raider character.</param>
    /// <param name="destroyedWithOwner">Technical names of the items destroyed with their owner (<see cref="ItemsDestroyedWithOwner"/>).</param>
    /// <exception cref="InvalidDataException">A component, effect or item transform table cannot be found or read.</exception>
    public static PlayerDownedDefinition Read(ItemSources sources, string characterClass, IReadOnlyList<string> destroyedWithOwner)
    {
        ArcBlueprints blueprints = new(sources);
        GameplayEffectReader effects = new(sources);
        ExportRef classExport = blueprints.Export(characterClass);
        ExportRef defaults = ArcBlueprints.ClassDefault(classExport);
        ExportRef health = blueprints.Component(classExport, HealthComponentName)
            ?? throw new InvalidDataException($"{characterClass} has no {HealthComponentName}");
        ExportRef inventory = blueprints.Component(classExport, InventoryComponentName)
            ?? throw new InvalidDataException($"{characterClass} has no {InventoryComponentName}");
        PropertyBag healthValues = sources.Defaults.Resolve(health);
        PropertyBag characterValues = blueprints.ScriptMembers(defaults);
        (IReadOnlyList<ItemTransform> brokenOnDeath, IReadOnlyList<ItemTransform> onDeath) = Transforms(sources, blueprints, inventory, DeathTableMember);
        (IReadOnlyList<ItemTransform> brokenOnExtraction, IReadOnlyList<ItemTransform> onExtraction) = Transforms(sources, blueprints, inventory, ExtractionTableMember);
        return new PlayerDownedDefinition(
            characterClass,
            sources.Number(healthValues, HealthComponentScript, "TimeToReviveFromDBNO", PlayerDownedDefaults.TimeToReviveFromDbno),
            sources.Flag(characterValues, CharacterScript, "bCanReviveFromDead", PlayerDownedDefaults.CanReviveFromDead),
            Effect(effects, EffectClass(sources, health, sources.Holder(health, "DBNOBleedEffect"), "DBNOBleedEffect"), GameNames.DownedEffects.Bleed),
            Effect(effects, EffectClass(sources, health, sources.Holder(health, "MovementIncreasedDBNOBleedEffect"), "MovementIncreasedDBNOBleedEffect"),
                GameNames.DownedEffects.MovementBleed),
            Effect(effects, EffectClass(sources, defaults, blueprints.ScriptHolder(defaults, "DBNOStatus"), "DBNOStatus"), GameNames.DownedEffects.Status),
            Effect(effects, EffectClass(sources, defaults, blueprints.ScriptHolder(defaults, "BleedBlockEffect"), "BleedBlockEffect"),
                GameNames.DownedEffects.BleedBlock),
            brokenOnDeath,
            onDeath,
            brokenOnExtraction,
            onExtraction,
            destroyedWithOwner);
    }

    /// <summary>
    /// Technical names of the items of <paramref name="items"/> destroyed rather than dropped when their owner dies
    /// (<c>bDestroyWhenOwnerDead</c> of the item class default, else the script class default), ordered by name (ordinal).
    /// </summary>
    /// <exception cref="InvalidDataException">An item class default's property header cannot be read.</exception>
    public static ImmutableArray<string> ItemsDestroyedWithOwner(ItemSources sources, IEnumerable<ItemAsset> items)
    {
        return [.. items
            .Where(item => sources.Derives(item.Class.ScriptClass, ItemBaseScript)
                && (StoredFlag(sources, item.Class.DefaultObject, DestroyWhenOwnerDeadMember)
                    ?? (PlayerDownedDefaults.DestroyedWithOwnerScriptClasses.Any(script => sources.Derives(item.Class.ScriptClass, script))
                        || PlayerDownedDefaults.DestroyWhenOwnerDead)))
            .Select(item => item.Row.TechnicalName)
            .Order(StringComparer.Ordinal)];
    }

    /// <summary>
    /// The bool member <paramref name="member"/> as the most derived object of <paramref name="target"/>'s archetype chain
    /// that stores it stores it, or <see langword="null"/> when none does. A stored bool is true exactly when its block
    /// marks it non-zero, so only the property headers are read: the values before it need not be understood.
    /// </summary>
    private static bool? StoredFlag(ItemSources sources, ExportRef target, string member)
    {
        foreach (ExportRef archetype in sources.Defaults.Archetypes(target))
        {
            int index = SchemaPrefix.IndexOf(sources.ChainOf(archetype), member);
            UnversionedHeader header = UnversionedHeader.Read(archetype.Package.Data, CookedPackage.StartOf(archetype.Export));
            if (header.Members.Where(stored => stored.Index == index).Select(stored => (bool?)stored.IsNonZero).FirstOrDefault() is { } nonZero)
            {
                return nonZero;
            }
        }

        return null;
    }

    /// <summary>The effect class export a member of <paramref name="owner"/> (stored in <paramref name="holder"/>) refers to.</summary>
    /// <exception cref="InvalidDataException">No object of the chain sets the member, or it cannot be resolved.</exception>
    private static ExportRef EffectClass(ItemSources sources, ExportRef owner, (PropertyBag Values, CookedPackage Package)? holder, string member)
    {
        return holder is ({ } values, { } package) && sources.Packages.Reference(package, values.Get<ObjectReference>(member).Value) is { } found
            ? found
            : throw new InvalidDataException($"{owner.Path}: {member} names no effect class in the game files");
    }

    /// <summary>The effect class <paramref name="effectClass"/>, which must be the class named <paramref name="expected"/>.</summary>
    /// <exception cref="InvalidDataException">The class has another name, or does not read.</exception>
    private static GameplayEffectDefinition Effect(GameplayEffectReader effects, ExportRef effectClass, string expected)
    {
        return effectClass.Export.Name == expected
            ? effects.Read(effectClass)
            : throw new InvalidDataException($"{effectClass.Path} is not the effect class {expected} ARES expects");
    }

    /// <summary>The broken and direct item transforms of the table a member of the inventory component names.</summary>
    /// <exception cref="InvalidDataException">The component names no table, or the table does not read.</exception>
    private static (IReadOnlyList<ItemTransform> Broken, IReadOnlyList<ItemTransform> Direct) Transforms(ItemSources sources, ArcBlueprints blueprints,
        ExportRef inventory, string member)
    {
        if (blueprints.ScriptHolder(inventory, member) is not ({ } values, { } package)
            || sources.Packages.Reference(package, values.Get<ObjectReference>(member).Value) is not { } table)
        {
            throw new InvalidDataException($"{inventory.Path}: {InventoryComponentScript}.{member} names no table in the game files");
        }

        PropertyBag tableValues = sources.Defaults.Resolve(table);
        return (TransformsOf(tableValues.Get<object[]>("BrokenItemTransforms", [])), TransformsOf(tableValues.Get<object[]>("DirectItemTransforms", [])));

        ItemTransform[] TransformsOf(object[] entries) => [.. entries.Cast<PropertyBag>().Select(entry => Transform(sources, table, entry))];
    }

    private static ItemTransform Transform(ItemSources sources, ExportRef table, PropertyBag entry)
    {
        ObjectReference output = entry.Get("OutputItem", new ObjectReference(0));
        ExportRef item = sources.Packages.Reference(table.Package, output.Value)
            ?? throw new InvalidDataException($"{table.Path}: an item transform names no output item");
        return new ItemTransform(
            entry.Get<string[]>("TargetItemTags", []),
            item.Export.Name,
            sources.Integer(entry, TransformScript, "OutputAmount", PlayerDownedDefaults.TransformOutputAmount));
    }
}
