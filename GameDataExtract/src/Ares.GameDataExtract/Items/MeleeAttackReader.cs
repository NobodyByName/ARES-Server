using System.Collections.Immutable;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Registry;
using Ares.GameDataExtract.World;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;

namespace Ares.GameDataExtract.Items;

/// <summary>
/// Reads the attacks of the catalogue's melee items (<see cref="MeleeAttackDefinition"/>): the entries of the metrics
/// asset (<c>UMeleeMetricsDataAsset</c>) the item's class refers to. The class default object itself holds a curve whose
/// layout is not known, so the asset is found by the class package's imports. A gun's class names the metrics of its bash.
/// </summary>
internal static class MeleeAttackReader
{
    private const string MeleeItemScriptClass = "UMeleeWeaponItem";
    private const string MetricsClass = "/Script/Angelscript.MeleeMetricsDataAsset";
    private const string AttackScriptStruct = "FMeleeAttackMetrics";
    private const string AttacksMember = "AttackMetrics";
    private const string PitchMember = "MaxVerticalDeltaAngle";
    private const string BashMember = "MeleeBash";
    private const string BashScriptStruct = "FFirearmMeleeBashSettings";
    private const string BashSwitchMember = "bHasWeaponMelee";
    private const string BashMetricsMember = "Metrics";
    private const int PositionDigits = 3;

    /// <summary>Every attack of every melee item and the bash of every gun, by the item's usable index and then in the asset's order.</summary>
    /// <exception cref="InvalidDataException">A melee item refers to more than one metrics asset, or one cannot be read.</exception>
    public static ImmutableArray<MeleeAttackDefinition> Read(ItemSources sources, IEnumerable<ItemAsset> items)
    {
        Dictionary<string, RegistryAsset> metrics = sources.AssetsOf(MetricsClass).ToDictionary(asset => asset.PackageName, StringComparer.Ordinal);
        return
        [
            .. items.SelectMany(item => sources.Derives(item.Class.ScriptClass, MeleeItemScriptClass) ? Attacks(sources, metrics, item)
                : FirearmReader.IsFirearm(sources, item) ? Bash(sources, item)
                : []),
        ];
    }

    /// <summary>The attack a metrics entry of the item class <paramref name="itemClass"/> describes.</summary>
    /// <exception cref="InvalidDataException">The entry names no attack, or a member holds a value of the wrong type.</exception>
    public static MeleeAttackDefinition Definition(ItemSources sources, string itemClass, PropertyBag attack)
    {
        string tag = Tag(attack);
        return tag.Length == 0 ? throw new InvalidDataException($"{itemClass}: an attack has no tag") : Definition(sources, itemClass, tag, attack);
    }

    private static MeleeAttackDefinition Definition(ItemSources sources, string itemClass, string tag, PropertyBag attack)
    {
        double[] pitch = attack.Get<double[]>(PitchMember, [MeleeAttackDefaults.MinimumPitch, MeleeAttackDefaults.MaximumPitch]);
        return new MeleeAttackDefinition(
            itemClass,
            tag,
            Number("Damage", MeleeAttackDefaults.Damage),
            Number("DamageRadius", MeleeAttackDefaults.DamageRadius),
            Number("StaminaCost", MeleeAttackDefaults.StaminaCost),
            Number("TransitionToDamageTime", MeleeAttackDefaults.WindUpSeconds),
            Number("DamageTime", MeleeAttackDefaults.DamageSeconds),
            Number("RecoveryTime", MeleeAttackDefaults.RecoverySeconds),
            sources.Flag(attack, AttackScriptStruct, "bCanCombo", fallback: false),
            Number("MinDelayBeforeNewAttack", MeleeAttackDefaults.MinimumDelaySeconds),
            Number("MaxDelayBeforeNewAttack", MeleeAttackDefaults.MaximumDelaySeconds),
            Number("AnimationSpeedScale", MeleeAttackDefaults.SpeedScale),
            pitch[0],
            pitch[1],
            [.. attack.Get<object[]>("MeleeSwingTransforms", []).Cast<PropertyBag>()
                .Select(place => DecimalRounding.Round(Reach(place), PositionDigits))]);

        double Number(string member, double fallback) => sources.Number(attack, AttackScriptStruct, member, fallback);
    }

    // The name of an attack; empty when it has none.
    private static string Tag(PropertyBag attack) =>
        attack.Get<PropertyBag?>("MeleeTag", null)?.Get("TagName", CookedPackage.NoneName) is { } tag and not CookedPackage.NoneName ? tag : "";

    // A gun's bash: the first attack of the metrics asset its class names, or none when it has no bash. It needs no name.
    private static IEnumerable<MeleeAttackDefinition> Bash(ItemSources sources, ItemAsset item)
    {
        if (sources.Holder(item.Class.DefaultObject, BashMember, BashSwitchMember) is not ({ } switched, _)
            || !sources.Flag(switched, BashScriptStruct, BashSwitchMember, fallback: false)
            || sources.Holder(item.Class.DefaultObject, BashMember, BashMetricsMember) is not ({ } own, { } package)
            || own.Get(BashMetricsMember, default(ObjectReference)).Value is not (var reference and not 0))
        {
            return [];
        }

        ExportRef metrics = sources.Packages.Reference(package, reference)
            ?? throw new InvalidDataException($"{item.Class.Path}: the metrics of its bash cannot be resolved");
        return sources.Defaults.Resolve(metrics).Get<object[]>(AttacksMember, []).Cast<PropertyBag>().Take(1)
            .Select(attack => Definition(sources, item.Class.Path, Tag(attack), attack));
    }

    // Where the sphere that hits is while the weapon is at a place: in front of it, the way the weapon points.
    private static Vector3D Reach(PropertyBag place)
    {
        Vector3D at = place.Get("Translation", default(Vector3D));
        Vector3D scale = place.Get("Scale3D", new Vector3D(1, 1, 1));
        Vector3D ahead = TransformMath.Rotate(place.Get("Rotation", Quaternion.Identity), new Vector3D(MeleeAttackDefaults.SwingReach * scale.X, 0, 0));
        return new Vector3D(at.X + ahead.X, at.Y + ahead.Y, at.Z + ahead.Z);
    }

    private static IEnumerable<MeleeAttackDefinition> Attacks(ItemSources sources, Dictionary<string, RegistryAsset> metrics, ItemAsset item)
    {
        RegistryAsset[] found = [.. item.Class.DefaultObject.Package.Header.ImportedPackageNames.Where(metrics.ContainsKey).Select(name => metrics[name])];
        return found switch
        {
            [] => [],
            [{ } asset] => sources.ReadAsset(asset).Get<object[]>(AttacksMember, []).Cast<PropertyBag>()
                .Select(attack => Definition(sources, item.Class.Path, attack)),
            _ => throw new InvalidDataException($"{item.Class.Path} refers to {found.Length} melee metrics assets"),
        };
    }
}
