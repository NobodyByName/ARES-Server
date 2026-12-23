using System.Collections.Immutable;
using Ares.GameDataExtract.Animations;
using Ares.GameDataExtract.Enemies;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Inventory;

namespace Ares.GameDataExtract.Items;

/// <summary>
/// Reads the firearms of the catalogue: the item classes deriving from <c>UFirearmItem</c> or <c>ULauncherItem</c>, from
/// their class default objects, and what their data assets say about their quality and their actor. What qualities and
/// upgrades change comes from <see cref="WeaponModifierReader"/>, the projectile from <see cref="FirearmProjectileReader"/>,
/// the spread and recoil from <see cref="WeaponHandlingReader"/>.
/// </summary>
internal sealed class FirearmReader
{
    private const string LauncherScriptClass = "ULauncherItem";
    private const string DataAssetScriptClass = "UItemDataAsset";

    private const string AmmoTypeMember = "AmmoType";
    private const string FalloffMember = "DamageFalloff";
    private const string ByChargeMember = "ChargeToDamageMultiplier";
    private const string MultiShotMember = "MultiShot";
    private const string PartialReloadStepsMember = "PartialReloadSteps";
    private const string LoudnessMember = "WeaponLoudnessAIPerception";

    private readonly ItemSources _sources;
    private readonly ItemClasses _classes;
    private readonly InventoryStructures _structures;
    private readonly ArcBlueprints _blueprints;
    private readonly WeaponModifierReader _modifiers;
    private readonly FirearmProjectileReader _projectiles;
    private readonly WeaponHandlingReader _handling;

    /// <summary>A reader over <paramref name="sources"/>.</summary>
    public FirearmReader(ItemSources sources, ItemClasses classes, InventoryStructures structures, WeaponModifierReader modifiers)
    {
        _sources = sources;
        _classes = classes;
        _structures = structures;
        _blueprints = new ArcBlueprints(sources);
        _modifiers = modifiers;
        _projectiles = new FirearmProjectileReader(sources);
        _handling = new WeaponHandlingReader(sources);
    }

    /// <summary>Every firearm class of <paramref name="items"/>, ordered by class path (ordinal).</summary>
    /// <exception cref="InvalidDataException">A firearm does not decode, or two items share its class.</exception>
    public ImmutableArray<FirearmDefinition> Read(IReadOnlyList<ItemAsset> items)
    {
        Dictionary<string, string> technicalNames = items.ToDictionary(item => item.Asset.PackageName, item => item.Row.TechnicalName, StringComparer.Ordinal);
        ItemAsset[] firearms = [.. items.Where(item => IsFirearm(_sources, item)).OrderBy(item => item.Class.Path, StringComparer.Ordinal)];
        return firearms.DistinctBy(item => item.Class.Path).Count() == firearms.Length
            ? [.. firearms.Select(item => Firearm(item, technicalNames))]
            : throw new InvalidDataException("Two firearm items share an item class");
    }

    /// <summary>Whether an item of the catalogue is a firearm.</summary>
    internal static bool IsFirearm(ItemSources sources, ItemAsset item) =>
        sources.Derives(item.Class.ScriptClass, FirearmNodes.FirearmScriptClass) || sources.Derives(item.Class.ScriptClass, LauncherScriptClass);

    private FirearmDefinition Firearm(ItemAsset item, Dictionary<string, string> technicalNames)
    {
        ItemClass type = item.Class;
        PropertyBag values = _classes.Defaults(type);
        string script = type.ScriptClass;
        int quality = _sources.Integer(item.Values, DataAssetScriptClass, "BaseQualityLevel", 0);
        return new FirearmDefinition(type.Path,
            Number("BaseClipSize", WeaponItemDefaults.ClipSize),
            Number("BaseFireRate", WeaponItemDefaults.FireRate),
            Number("BaseReloadTime", WeaponItemDefaults.BaseReloadSeconds),
            Number("BaseCameraZoomTime", WeaponItemDefaults.ZoomSeconds),
            Number("ZoomRetriggerDelay", WeaponItemDefaults.ZoomRetriggerSeconds),
            Number("PartialReloadDuration", WeaponItemDefaults.PartialReloadSeconds),
            Number("ReloadGraceTime", WeaponItemDefaults.ReloadGraceSeconds),
            Number("AutoReloadDelay", WeaponItemDefaults.AutoReloadDelaySeconds),
            Number("InputBufferMaxWaitTime", WeaponItemDefaults.InputBufferSeconds),
            _sources.Flag(values, script, "bPartialReload", WeaponItemDefaults.PartialReload),
            PartialReloadSteps(type),
            Number("PartialReloadAnimationScale", WeaponItemDefaults.PartialReloadAnimationScale),
            ItemDefinitionReaders.ModSlots(_sources, _structures, type),
            new FirearmDamage(
                Number("BasePhysicalDamage", WeaponItemDefaults.BasePhysicalDamage),
                // A launcher's projectile knows no critical bones.
                _sources.Derives(script, FirearmNodes.FirearmScriptClass) ? Number("CriticalDamageMultiplier", WeaponItemDefaults.CriticalDamageMultiplier) : 1,
                Number("AIArmorDamageMultiplier", WeaponItemDefaults.AiArmorDamageMultiplier),
                Number("AIArmorPropagationMultiplier", WeaponItemDefaults.AiArmorPropagationMultiplier),
                Number("AIWeakSpotDamageMultiplier", WeaponItemDefaults.AiWeakSpotDamageMultiplier),
                _sources.Flag(values, script, "bNoHealthDamageWhileArmored", WeaponItemDefaults.SparesHealthWhileShielded),
                Curve(type, FalloffMember),
                Curve(type, ByChargeMember)),
            AmmoType(technicalNames, type),
            script,
            (FiringMode)_sources.Byte(values, script, "FiringMode", (byte)DefaultFiring(script)),
            _sources.Integer(values, script, "BurstSize", WeaponItemDefaults.BurstSize),
            Projectiles(type, values),
            Number("BaseCooldownTime", WeaponItemDefaults.CooldownSeconds),
            _sources.Flag(values, script, "bOneAmmoReloadsFullClip", WeaponItemDefaults.OneAmmoReloadsFullClip),
            _sources.Flag(values, script, "bLoopingReloads", WeaponItemDefaults.LoopingReloads)
                ? new LoopingReload(
                    Number("LoopingReloadEntryTime", WeaponItemDefaults.LoopingReloadEntrySeconds),
                    Number("LoopingReloadLoopTime", WeaponItemDefaults.LoopingReloadLoopSeconds),
                    Number("LoopingReloadExitTime", WeaponItemDefaults.LoopingReloadExitSeconds),
                    _sources.Integer(values, script, "LoopingReloadBaseAmount", WeaponItemDefaults.LoopingReloadBaseAmount))
                : null,
            Number("BaseBurnRate", WeaponItemDefaults.BurnRate) * UpgradedBurnRatio(item, quality),
            _sources.Flag(values, script, "bBlockSprintDuringPrimaryUse", WeaponItemDefaults.BlocksSprint),
            Mechanism(values, script),
            _projectiles.Read(type, values),
            AiLoudness(item),
            quality,
            _modifiers.Qualities(type),
            _modifiers.Upgrades(type),
            _handling.Spread(type),
            _handling.Recoil(type));

        double Number(string member, double fallback) => _sources.Number(values, script, member, fallback);
    }

    /// <summary>The firing mode a class that sets none takes from its script class: a charged burst fires bursts, a beam is automatic.</summary>
    private FiringMode DefaultFiring(string script)
    {
        return _sources.Derives(script, FirearmNodes.ChargedBurstScriptClass) ? FiringMode.Burst
            : _sources.Derives(script, FirearmNodes.BeamScriptClass) ? FiringMode.Auto
            : WeaponItemDefaults.Firing;
    }

    /// <summary>The ratio of an upgraded variation's burn rate to its class's.</summary>
    private double UpgradedBurnRatio(ItemAsset item, int quality)
    {
        return !_sources.Flag(item.Values, DataAssetScriptClass, "bIsUpgradedVariation", false) ? 1
            : quality > 0 ? WeaponItemDefaults.UpgradedQualityBurnRatio
            : WeaponItemDefaults.UpgradedBurnRatio;
    }

    /// <summary>What the firearm does between the press of its trigger and its shot, by its script class; null for a plain one.</summary>
    private FirearmMechanism? Mechanism(PropertyBag values, string script)
    {
        if (_sources.Derives(script, FirearmNodes.DoubleActionScriptClass))
        {
            DoubleActionMechanism defaults = FirearmMechanismDefaults.DoubleAction;
            return new DoubleActionMechanism(Number("TriggerDelay", defaults.TriggerSeconds), Number("TriggerDelayADS", defaults.AimedTriggerSeconds),
                Number("PostFireSettleDelayADS", defaults.AimedSettleSeconds));
        }

        if (_sources.Derives(script, FirearmNodes.ChargedBurstScriptClass))
        {
            ChargedBurstMechanism defaults = FirearmMechanismDefaults.ChargedBurst;
            return new ChargedBurstMechanism(_sources.Integer(values, script, "MinBurstSize", defaults.MinBurst), Number("FirstChargeDelaySec", defaults.FirstChargeSeconds),
                Number("ChargeTimePerExtraShot", defaults.SecondsPerExtraShot), Number("ExtraNotAdsWindupSec", defaults.HipWindupSeconds),
                _sources.Flag(values, script, "bNoExtraWindupWhenCombat", defaults.NoWindupInCombat));
        }

        if (_sources.Derives(script, FirearmNodes.RailgunScriptClass))
        {
            RailgunMechanism defaults = FirearmMechanismDefaults.Railgun;
            return new RailgunMechanism(Number("FirstChargeDelay", defaults.ChargeSeconds), Number("ExtraNotAdsWindupSec", defaults.HipWindupSeconds),
                _sources.Flag(values, script, "bNoExtraWindupWhenCombat", defaults.NoWindupInCombat), _sources.Integer(values, script, "MaxHits", defaults.MaxHits),
                Number("PerHitDamageMultipier", defaults.DamagePerHit));
        }

        if (_sources.Derives(script, FirearmNodes.BeamScriptClass))
        {
            BeamMechanism defaults = FirearmMechanismDefaults.Beam;
            return new BeamMechanism(Number("FirstChargeDelay", defaults.ChargeSeconds), Number("DamageRampPerHit", defaults.RampPerHit),
                Number("DamageRampDecayPerSecond", defaults.RampDecayPerSecond));
        }

        if (!_sources.Derives(script, FirearmNodes.EnergyShotgunScriptClass))
        {
            return null;
        }

        EnergyShotgunMechanism shotgun = FirearmMechanismDefaults.EnergyShotgun;
        return new EnergyShotgunMechanism(_sources.Integer(values, script, "HitsForFullDamage", shotgun.HitsForFullDamage),
            Number("HighDispersionValue", shotgun.WideDispersion), Number("MaxRangeHighDispersion", shotgun.WideRange),
            Number("LowDispersionValue", shotgun.NarrowDispersion), Number("MaxRangeLowDispersion", shotgun.NarrowRange));

        double Number(string member, double fallback) => _sources.Number(values, script, member, fallback);
    }

    /// <summary>Projectiles of one shot: those of the groups of the firearm's own spread, or its plain count.</summary>
    /// <exception cref="InvalidDataException">A firearm with a spread of its own has no group.</exception>
    private int Projectiles(ItemClass type, PropertyBag values)
    {
        if (!_sources.Flag(values, type.ScriptClass, "bUseCustomMultiShotDispersion", false))
        {
            return _sources.Integer(values, type.ScriptClass, "ProjectilesPerShot", WeaponItemDefaults.ProjectilesPerShot);
        }

        int projectiles = values.Get<object[]>(MultiShotMember, []).Cast<PropertyBag>().Sum(group => group.Get("Projectiles", 0));
        return projectiles > 0 ? projectiles : throw new InvalidDataException($"{type.Path}: its spread has no projectiles");
    }

    /// <summary>The gameplay tag of how loud ARCs hear the firearm's shots, which its actor's class holds.</summary>
    private string AiLoudness(ItemAsset item)
    {
        string actor = item.Values.Get("ItemActorClass", SoftObjectPath.Null).Path;
        return actor.Length > 0 && _blueprints.ScriptHolder(ArcBlueprints.ClassDefault(_blueprints.Export(actor)), LoudnessMember) is ({ } own, _)
            ? own.Get<PropertyBag>(LoudnessMember).Get("TagName", WeaponItemDefaults.AiLoudness)
            : WeaponItemDefaults.AiLoudness;
    }

    /// <summary>Technical name of the catalogue item the most derived class of a firearm's chain names as its <c>AmmoType</c>, or null.</summary>
    /// <exception cref="InvalidDataException">The reference names no catalogue item.</exception>
    private string? AmmoType(Dictionary<string, string> technicalNames, ItemClass type)
    {
        if (_sources.Holder(type.DefaultObject, AmmoTypeMember) is not ({ } own, { } package)
            || own.Get<ObjectReference>(AmmoTypeMember) is not { Value: not 0 } reference)
        {
            return null;
        }

        string ammo = ItemSources.ImportedPackage(package, reference);
        return technicalNames.TryGetValue(ammo, out string? name) ? name
            : throw new InvalidDataException($"{type.Path}: {AmmoTypeMember} names {ammo}, which is no catalogue item");
    }

    /// <summary>The keys of the curve the most derived class of a firearm's chain names in <paramref name="member"/>, or none.</summary>
    /// <exception cref="InvalidDataException">The curve cannot be resolved or does not decode.</exception>
    private IReadOnlyList<FloatCurveKey> Curve(ItemClass type, string member)
    {
        if (_sources.Holder(type.DefaultObject, member) is not ({ } own, { } package) || own.Get<ObjectReference>(member).Value == 0)
        {
            return [];
        }

        ExportRef curve = _sources.Packages.Reference(package, own.Get<ObjectReference>(member).Value)
            ?? throw new InvalidDataException($"{type.Path}: the {member} curve cannot be resolved");
        return CurveKeyReader.ReadUnweighted(curve.Package, curve.Export);
    }

    /// <summary>The <c>PartialReloadSteps</c> the most derived class of a firearm's chain sets, in order, or none.</summary>
    /// <exception cref="InvalidDataException">A step member holds no number.</exception>
    private PartialReloadStep[] PartialReloadSteps(ItemClass type)
    {
        return _sources.Holder(type.DefaultObject, PartialReloadStepsMember) is ({ } own, _)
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
}
