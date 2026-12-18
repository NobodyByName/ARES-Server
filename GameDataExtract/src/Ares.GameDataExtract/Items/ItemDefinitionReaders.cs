using System.Collections.Immutable;
using Ares.GameDataExtract.Animations;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Inventory;

namespace Ares.GameDataExtract.Items;

/// <summary>
/// Reads the per-class item tables: firearms (item classes deriving from <c>UFirearmItem</c>), weapon mods (deriving from
/// <c>UWeaponModItem</c>) and shields (the classes of armor items) from their class default objects, augments and loadout
/// frames from their data assets. A shield's armor zones are stored whole (an array), its charge-up config member by
/// member over the struct's defaults.
/// </summary>
internal static class ItemDefinitionReaders
{
    private const string FirearmScriptClass = "UFirearmItem";
    private const string AmmoTypeMember = "AmmoType";
    private const string ModScriptClass = "UWeaponModItem";
    private const string ModDataMember = "ModData";
    private const string BakedDeltaMember = "BakedModifiersDelta";
    private const string ModSlotsMember = "ModSlots";
    private const string FalloffMember = "DamageFalloff";
    private const string QualitySetMember = "FixedWeaponQuailitySet";
    private const string ReloadModifiersMember = "Reload Time Modifier Set";
    private const string PartialReloadStepsMember = "PartialReloadSteps";
    private const string AugmentScriptClass = "UAugmentItemDataAsset";
    private const string ArmorZonesMember = "ArmorZones";
    private const string ChargeUpMember = "EquipChargeUpConfig";
    private const string ArmorZonePrefix = "EArmorZone::";

    /// <summary>Every firearm class of the catalogue's items, ordered by class path (ordinal).</summary>
    public static ImmutableArray<FirearmDefinition> Firearms(ItemSources sources, ItemClasses classes, InventoryStructures structures, IReadOnlyList<ItemAsset> items)
    {
        Dictionary<string, string> technicalNames = items.ToDictionary(item => item.Asset.PackageName, item => item.Row.TechnicalName, StringComparer.Ordinal);
        return [.. DistinctClasses(items.Where(item => sources.Derives(item.Class.ScriptClass, FirearmScriptClass)))
            .Select(type => Firearm(sources, classes, structures, technicalNames, type))];
    }

    /// <summary>Every weapon mod class of the catalogue's items, ordered by class path (ordinal).</summary>
    /// <exception cref="InvalidDataException">A baked modifier member holds no number.</exception>
    public static ImmutableArray<WeaponModDefinition> WeaponMods(ItemSources sources, ItemClasses classes, IEnumerable<ItemAsset> items)
    {
        return [.. DistinctClasses(items.Where(item => sources.Derives(item.Class.ScriptClass, ModScriptClass))).Select(type =>
        {
            PropertyBag? delta = classes.Defaults(type).Get<PropertyBag?>(ModDataMember, null)?.Get<PropertyBag?>(BakedDeltaMember, null);
            return new WeaponModDefinition(type.Path,
                StatModifier(delta, "ClipSize"), StatModifier(delta, "FireRate"), StatModifier(delta, "ReloadTime"));
        })];

        // A cooked struct leaves out members at their zero default.
        static WeaponStatModifier StatModifier(PropertyBag? delta, string stat) => delta?.Get<PropertyBag?>(stat, null) is { } block
            ? new WeaponStatModifier(Number(block, stat, "Add"), Number(block, stat, "AddMultiply"), Number(block, stat, "Multiply"))
            : WeaponStatModifier.None;

        static double Number(PropertyBag block, string stat, string member) => block.Get<object>(member, 0.0) switch
        {
            double value => value,
            float value => value,
            { } other => throw new InvalidDataException($"{BakedDeltaMember}.{stat}.{member} holds a {other.GetType().Name}, not a number"),
        };
    }

    /// <summary>Every shield class of the catalogue's armor items, ordered by class path (ordinal).</summary>
    public static ImmutableArray<ShieldDefinition> Shields(ItemSources sources, ItemClasses classes, IEnumerable<ItemAsset> items)
    {
        return [.. DistinctClasses(items.Where(item => item.Row.Category == ItemCategory.Armor)).Select(type =>
        {
            PropertyBag values = classes.Defaults(type);
            string script = type.ScriptClass;
            PropertyBag? chargeUp = values.Get<PropertyBag?>(ChargeUpMember, null);
            return new ShieldDefinition(type.Path,
                sources.Number(values, script, "MaxArmorHealth"),
                sources.Number(values, script, "DamageMitigationPerPlate"),
                sources.Number(values, script, "DurabilityLossFromArmorDamage", ShieldItemDefaults.DurabilityLossFromArmorDamage),
                values.Contains(ArmorZonesMember) ? [.. values.Get<object[]>(ArmorZonesMember).Select(Zone)] : ShieldItemDefaults.ArmorZones,
                new ShieldChargeUp(
                    ChargeUpNumber(chargeUp, "ArmorPerSecond", ShieldItemDefaults.ChargeUpArmorPerSecond),
                    ChargeUpNumber(chargeUp, "ReceivePeriod", ShieldItemDefaults.ChargeUpReceivePeriod),
                    ChargeUpNumber(chargeUp, "InitialExtraDelay", ShieldItemDefaults.ChargeUpInitialExtraDelay)));
        })];
    }

    /// <summary>Every augment of the catalogue, by usable index.</summary>
    public static ImmutableArray<AugmentDefinition> Augments(ItemSources sources, InventoryStructures structures, IEnumerable<ItemAsset> items)
    {
        return [.. items.Where(item => item.Asset.ClassPath == ItemAssetSchemas.AugmentItemDataAssetClass).Select(item => new AugmentDefinition(
            item.Row.TechnicalName,
            item.Row.AssetId,
            structures.Referenced(item.Package, item.Values, "LoadoutFrameDataAsset").AssetId,
            sources.Number(item.Values, AugmentScriptClass, "MaxWeight", ItemDataRules.DefaultAugmentMaxWeight)))];
    }

    /// <summary>Every loadout frame of the registry, ordered by technical name (ordinal).</summary>
    public static ImmutableArray<LoadoutFrameDefinition> LoadoutFrames(InventoryStructures structures)
    {
        return [.. structures.PackagesOf(InventoryStructures.LoadoutFrameClass)
            .Select(structures.Get)
            .OrderBy(frame => frame.Asset.AssetName, StringComparer.Ordinal)
            .Select(frame => new LoadoutFrameDefinition(frame.Asset.AssetName, frame.AssetId,
            [
                .. InventoryStructures.Containers(frame).Select(container => new LoadoutFrameContainer(
                    container.Get<byte>("Type", 0),
                    structures.Referenced(frame.Package, container, "ContainerSlotDataAsset").AssetId)),
            ]))];
    }

    /// <summary>An armor zone as a block stores it: its enum name or its value.</summary>
    /// <exception cref="InvalidDataException">The value is not a known armor zone.</exception>
    internal static ArmorZone Zone(object value) => value switch
    {
        string name when name.StartsWith(ArmorZonePrefix, StringComparison.Ordinal)
            && Enum.TryParse(name[ArmorZonePrefix.Length..], ignoreCase: false, out ArmorZone zone) && Enum.IsDefined(zone) => zone,
        byte number when Enum.IsDefined((ArmorZone)number) => (ArmorZone)number,
        _ => throw new InvalidDataException($"Unknown armor zone {value}"),
    };

    private static double ChargeUpNumber(PropertyBag? config, string member, double fallback) => config?.Get<object?>(member, null) switch
    {
        null => fallback,
        double value => value,
        float value => value,
        { } other => throw new InvalidDataException($"{ChargeUpMember}.{member} holds a {other.GetType().Name}, not a number"),
    };

    private static IEnumerable<ItemClass> DistinctClasses(IEnumerable<ItemAsset> items) =>
        items.Select(item => item.Class).DistinctBy(type => type.Path).OrderBy(type => type.Path, StringComparer.Ordinal);

    private static FirearmDefinition Firearm(ItemSources sources, ItemClasses classes, InventoryStructures structures,
        IReadOnlyDictionary<string, string> technicalNames, ItemClass type)
    {
        PropertyBag values = classes.Defaults(type);
        string script = type.ScriptClass;
        return new FirearmDefinition(type.Path,
            sources.Number(values, script, "BaseClipSize", WeaponItemDefaults.ClipSize),
            sources.Number(values, script, "BaseFireRate", WeaponItemDefaults.FireRate),
            sources.Number(values, script, "BaseReloadTime", WeaponItemDefaults.BaseReloadSeconds),
            ReloadModifiers(sources, type),
            sources.Number(values, script, "BaseCameraZoomTime", WeaponItemDefaults.ZoomSeconds),
            sources.Number(values, script, "PartialReloadDuration", WeaponItemDefaults.PartialReloadSeconds),
            sources.Number(values, script, "ReloadGraceTime", WeaponItemDefaults.ReloadGraceSeconds),
            sources.Number(values, script, "AutoReloadDelay", WeaponItemDefaults.AutoReloadDelaySeconds),
            sources.Flag(values, script, "bPartialReload", WeaponItemDefaults.PartialReload),
            PartialReloadSteps(sources, type),
            sources.Number(values, script, "PartialReloadAnimationScale", WeaponItemDefaults.PartialReloadAnimationScale),
            ModSlots(sources, structures, type),
            sources.Number(values, script, "BasePhysicalDamage", WeaponItemDefaults.BasePhysicalDamage),
            sources.Number(values, script, "AIArmorDamageMultiplier", WeaponItemDefaults.AiArmorDamageMultiplier),
            sources.Number(values, script, "AIArmorPropagationMultiplier", WeaponItemDefaults.AiArmorPropagationMultiplier),
            sources.Number(values, script, "AIWeakSpotDamageMultiplier", WeaponItemDefaults.AiWeakSpotDamageMultiplier),
            Falloff(sources, type),
            AmmoType(sources, technicalNames, type),
            script,
            (FiringMode)sources.Byte(values, script, "FiringMode", (byte)WeaponItemDefaults.Firing),
            sources.Integer(values, script, "BurstSize", WeaponItemDefaults.BurstSize),
            sources.Integer(values, script, "ProjectilesPerShot", WeaponItemDefaults.ProjectilesPerShot),
            sources.Number(values, script, "BaseCooldownTime", WeaponItemDefaults.CooldownSeconds),
            sources.Flag(values, script, "bOneAmmoReloadsFullClip", WeaponItemDefaults.OneAmmoReloadsFullClip),
            sources.Flag(values, script, "bLoopingReloads", WeaponItemDefaults.LoopingReloads)
                ? new LoopingReload(
                    sources.Number(values, script, "LoopingReloadEntryTime", WeaponItemDefaults.LoopingReloadEntrySeconds),
                    sources.Number(values, script, "LoopingReloadLoopTime", WeaponItemDefaults.LoopingReloadLoopSeconds),
                    sources.Number(values, script, "LoopingReloadExitTime", WeaponItemDefaults.LoopingReloadExitSeconds),
                    sources.Integer(values, script, "LoopingReloadBaseAmount", WeaponItemDefaults.LoopingReloadBaseAmount))
                : null);
    }

    /// <summary>Technical name of the catalogue item the most derived class of a firearm's chain names as its <c>AmmoType</c>, or null.</summary>
    /// <exception cref="InvalidDataException">The reference names no catalogue item.</exception>
    private static string? AmmoType(ItemSources sources, IReadOnlyDictionary<string, string> technicalNames, ItemClass type)
    {
        if (sources.Holder(type.DefaultObject, AmmoTypeMember) is not ({ } own, { } package)
            || own.Get<ObjectReference>(AmmoTypeMember) is not { Value: not 0 } reference)
        {
            return null;
        }

        string ammo = ItemSources.ImportedPackage(package, reference);
        return technicalNames.TryGetValue(ammo, out string? name) ? name
            : throw new InvalidDataException($"{type.Path}: {AmmoTypeMember} names {ammo}, which is no catalogue item");
    }

    /// <summary>The keys of the damage falloff curve the most derived class of a firearm's chain sets, or none.</summary>
    /// <exception cref="InvalidDataException">The curve cannot be resolved or does not decode.</exception>
    private static IReadOnlyList<FloatCurveKey> Falloff(ItemSources sources, ItemClass type)
    {
        if (sources.Holder(type.DefaultObject, FalloffMember) is not ({ } own, { } package)
            || own.Get<ObjectReference>(FalloffMember).Value == 0)
        {
            return [];
        }

        ExportRef curve = sources.Packages.Reference(package, own.Get<ObjectReference>(FalloffMember).Value)
            ?? throw new InvalidDataException($"{type.Path}: the {FalloffMember} curve cannot be resolved");
        return CurveKeyReader.ReadUnweighted(curve.Package, curve.Export);
    }

    /// <summary>Asset ids of the mod slot assets a weapon class's <c>ModSlots</c> name, in slot order.</summary>
    internal static long[] ModSlots(ItemSources sources, InventoryStructures structures, ItemClass type)
    {
        return sources.Holder(type.DefaultObject, ModSlotsMember) is ({ } own, { } package)
            ? [.. own.Get<object[]>(ModSlotsMember).Cast<PropertyBag>().Select(slot => structures.Referenced(package, slot, "ModSlotAsset").AssetId)]
            : [];
    }

    /// <summary>The <c>PartialReloadSteps</c> the most derived class of a firearm's chain sets, in order, or none.</summary>
    /// <exception cref="InvalidDataException">A step member holds no number.</exception>
    private static PartialReloadStep[] PartialReloadSteps(ItemSources sources, ItemClass type)
    {
        return sources.Holder(type.DefaultObject, PartialReloadStepsMember) is ({ } own, _)
            ? [.. own.Get<object[]>(PartialReloadStepsMember).Cast<PropertyBag>().Select(step => new PartialReloadStep(
                Number(step, "EntryTime"), Number(step, "PartialTime"), step.Get("bResizes", false), Number(step, "ResizeWeight")))]
            : [];

        // A cooked struct leaves out members at their zero default.
        static double Number(PropertyBag step, string member) => step.Get<object>(member, 0.0) switch
        {
            double value => value,
            float value => value,
            { } other => throw new InvalidDataException($"FPartialReloadStep.{member} holds a {other.GetType().Name}, not a number"),
        };
    }

    /// <summary>The <c>Reload Time Modifier Set</c> of a firearm's fixed quality set (a Blueprint class's default object), or none.</summary>
    private static double[] ReloadModifiers(ItemSources sources, ItemClass type)
    {
        if (sources.Holder(type.DefaultObject, QualitySetMember) is not ({ } own, { } package)
            || sources.Packages.Reference(package, own.Get<ObjectReference>(QualitySetMember).Value) is not { } set)
        {
            return [];
        }

        // A class reference names the Blueprint class; its default object holds the values.
        ExportRef defaults = set.Export.Name.StartsWith("Default__", StringComparison.Ordinal) ? set
            : new ExportRef(set.Package, set.Package.Exports.Single(export => export.Name == "Default__" + set.Export.Name));
        return [.. sources.Defaults.Resolve(defaults).Get<object[]>(ReloadModifiersMember, []).Select(value => value switch
        {
            double number => number,
            float number => number,
            _ => throw new InvalidDataException($"{set.Path}: {ReloadModifiersMember} holds a {value.GetType().Name}"),
        })];
    }
}
