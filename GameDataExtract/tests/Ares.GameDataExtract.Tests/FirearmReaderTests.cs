using Ares.Common.GameData;
using Ares.GameDataExtract.Blueprints;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Registry;
using Ares.GameDataExtract.Scripts;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Scripts;

namespace Ares.GameDataExtract.Tests;

/// <summary>
/// The firearm tables over a few made-up Blueprint classes: a weapon, its projectile with the effects and the item it names,
/// and the quality set, upgrades and mods that change the weapon.
/// </summary>
public sealed class FirearmReaderTests
{
    private const string Script = ScriptLayouts.ScriptPackage;
    private const string FirearmScript = Script + "FirearmItem";
    private const string ChargedBurstScript = Script + "ChargedBurstWeapon";
    private const string BeamScript = Script + "BeamFirearm";
    private const string LauncherScript = Script + "AntiArcLauncher";
    private const string ProjectileScript = Script + "ModifiedProjectileBase";
    private const string HitTargetScript = Script + "PioneerHitResultTargetType";
    private const string SphereScript = Script + "PioneerSphereTargetType";
    private const string QualitySetScript = Script + "WeaponQualitySet";
    private const string UpgradeScript = Script + "ItemUpgradeNodeData";
    private const string ModScript = Script + "WeaponModItem";
    private const string SpreadScript = Script + "DispersionStateDataAsset";
    private const string RecoilScript = Script + "RecoilProfileDataAsset";
    private const string SpreadStruct = "FDispersionBaseStateSettings";
    private const string ModeStruct = "FDispersionBaseMode";
    private const string WorldItemScript = "/Script/Engine.Actor";
    private const string FunctionClass = "/Script/CoreUObject.Function";
    private const string GeneratedClass = "/Script/Engine.BlueprintGeneratedClass";
    private const string AddFunction = Script + "WeaponModifierStatics:ModifierAdd";
    private const string LevelFunction = Script + "WeaponModifierStatics:GetModifierFromFloatArray";

    private const string Weapon = "/Game/Weapons/BP_Weapon";
    private const string WeaponBase = "/Game/Weapons/BP_WeaponBase";
    private const string Projectile = "/Game/Weapons/BP_Projectile";
    private const string Effect = "/Game/Effects/GE_Impact";
    private const string Sphere = "/Game/Effects/TT_Blast";
    private const string Fire = "/Game/Items/BP_Fire";
    private const string QualitySet = "/Game/Weapons/BP_QualitySet";
    private const string Upgrade = "/Game/Weapons/DA_Upgrade";
    private const string EmptyUpgrade = "/Game/Weapons/DA_EmptyUpgrade";
    private const string Mod = "/Game/Weapons/BP_Magazine";
    private const string ModBase = "/Game/Weapons/BP_MagazineBase";
    private const string Profile = "/Game/Weapons/DA_Profile";

    private const string ExplosiveTag = "Attribute.Damage.Explosive";
    private const string LevelsMember = "NumbersByLevel";
    private const string FloatProperty = "FloatProperty";
    private const string ArrayProperty = "ArrayProperty";
    private const string None = "None";

    /// <summary>The reference to the first object a class refers to; -1 is its super class.</summary>
    private const int FirstReference = -2;

    private const ulong ClassHash = 1;
    private const ulong DefaultObjectHash = 2;

    private static readonly string[] s_scripts =
    [
        FirearmScript, LauncherScript, ProjectileScript, HitTargetScript, SphereScript, QualitySetScript, UpgradeScript, ModScript, WorldItemScript, FunctionClass,
        GeneratedClass, AddFunction, LevelFunction, GameplayEffectSchemas.GameplayEffectClass, ItemAssetSchemas.ProjectileMovementClass, ChargedBurstScript, BeamScript,
        SpreadScript, RecoilScript,
    ];

    /// <summary>The names the functions and the member list of a class with a function use.</summary>
    private static readonly string[] s_functionNames =
        ["Stats", "ReturnValue", "WeaponQuality", nameof(WeaponStat.PhysicalDamage), nameof(WeaponStat.ClipSize), LevelsMember, FloatProperty, ArrayProperty, None];

    private static readonly ScriptTypeSchemas s_schemas = ScriptLayouts.Current.Schemas(ItemAssetSchemas.Natives);

    [Fact]
    public void A_firearm_takes_its_class_members_over_the_script_defaults()
    {
        FirearmDefinition firearm = Read(Blueprint(Weapon, FirearmScript, Block("UFirearmItem",
            ("BaseClipSize", BitConverter.GetBytes(22.0)), ("BaseReloadTime", BitConverter.GetBytes(2.5)), ("BasePhysicalDamage", BitConverter.GetBytes(9.5)),
            ("CriticalDamageMultiplier", BitConverter.GetBytes(1.75)), ("FiringMode", [(byte)FiringMode.Auto]), ("bBlockSprintDuringPrimaryUse", [0]))));

        Assert.Equal(($"{Weapon}.BP_Weapon_C", "UFirearmItem"), (firearm.ItemClass, firearm.ScriptClass));
        Assert.Equal((22.0, 2.5, 9.5, 1.75), (firearm.ClipSize, firearm.BaseReloadSeconds, firearm.Damage.Physical, firearm.Damage.CriticalMultiplier));
        Assert.Equal((FiringMode.Auto, false), (firearm.FiringMode, firearm.BlocksSprint));
        Assert.Equal((WeaponItemDefaults.FireRate, WeaponItemDefaults.ZoomSeconds, WeaponItemDefaults.BurnRate, WeaponItemDefaults.AiArmorPropagationMultiplier),
            (firearm.FireRate, firearm.ZoomSeconds, firearm.BurnRate, firearm.Damage.AiArmorPropagation));
        Assert.Equal((WeaponItemDefaults.BurstSize, WeaponItemDefaults.ProjectilesPerShot, WeaponItemDefaults.AiLoudness),
            (firearm.BurstSize, firearm.ProjectilesPerShot, firearm.AiLoudness));
        Assert.Equal((null, null, null), (firearm.Mechanism, firearm.Projectile, firearm.AmmoType));
        Assert.Empty(firearm.Qualities);
        Assert.Empty(firearm.Upgrades);
    }

    [Fact]
    public void A_firearm_takes_the_members_its_class_leaves_out_from_its_parent_class()
    {
        FirearmDefinition firearm = Read(
            Blueprint(Weapon, WeaponBase, Block("UFirearmItem", ("BaseFireRate", BitConverter.GetBytes(450.0)))),
            Blueprint(WeaponBase, FirearmScript, Block("UFirearmItem", ("BaseClipSize", BitConverter.GetBytes(22.0)), ("BaseFireRate", BitConverter.GetBytes(300.0)))));

        Assert.Equal((22.0, 450.0), (firearm.ClipSize, firearm.FireRate));
    }

    [Theory]
    [InlineData(FirearmScript, FiringMode.Single)]
    [InlineData(ChargedBurstScript, FiringMode.Burst)]
    [InlineData(BeamScript, FiringMode.Auto)]
    public void A_class_that_sets_no_firing_mode_takes_its_script_class_one(string script, FiringMode expected)
    {
        byte[] members = Block("UFirearmItem", ("BaseClipSize", BitConverter.GetBytes(22.0)));

        Assert.Equal(expected, Read(Blueprint(Weapon, script, members)).FiringMode);
    }

    [Fact]
    public void Only_a_firearm_that_loads_round_by_round_has_a_looping_reload()
    {
        (string, byte[]) entry = ("LoopingReloadEntryTime", BitConverter.GetBytes(0.75));
        (string, byte[]) amount = ("LoopingReloadBaseAmount", BitConverter.GetBytes(2));

        Assert.Equal(new LoopingReload(0.75, WeaponItemDefaults.LoopingReloadLoopSeconds, WeaponItemDefaults.LoopingReloadExitSeconds, 2),
            Read(Blueprint(Weapon, FirearmScript, Block("UFirearmItem", ("bLoopingReloads", [1]), entry, amount))).LoopingReload);
        Assert.Null(Read(Blueprint(Weapon, FirearmScript, Block("UFirearmItem", entry, amount))).LoopingReload);
    }

    [Fact]
    public void A_firearm_spreads_as_the_profile_its_class_or_its_parents_name()
    {
        byte[] moving = Block(ModeStruct, ("Dispersion", BitConverter.GetBytes(3.5)), ("ModifierMode", [(byte)SpreadModifierMode.Override]),
            ("bOverrideZoomDispersion", [1]), ("ZoomDispersionScale", BitConverter.GetBytes(0.5)));
        byte[] settings = Block(SpreadStruct, ("StandMoving", moving), ("FireDispersionGainPattern", Curve((0, 1.5f), (4, 2.5f))), ("SampleCount", BitConverter.GetBytes(4)),
            ("MaxDispersion", BitConverter.GetBytes(12.0)), ("bLinearRecovery", [1]));

        SpreadProfile spread = Read(
            Blueprint(Weapon, WeaponBase),
            Blueprint(WeaponBase, FirearmScript, Block("UFirearmItem", ("DispersionProfile", BitConverter.GetBytes(FirstReference))), [Profile]),
            Asset(Profile, SpreadScript, Block("UDispersionStateDataAsset", ("Settings", settings)))).Spread;

        Assert.Equal(SpreadMode.Default with { Amount = 3.5, ModifierMode = SpreadModifierMode.Override, OverridesZoom = true, ZoomScale = 0.5 },
            spread.Modes[(int)SpreadState.StandMoving]);
        Assert.Equal(SpreadMode.Default, spread.Modes[(int)SpreadState.Standing]);
        Assert.Equal([new FloatCurveKey(0, 1.5f, CurveInterpolation.Linear, 0, 0), new FloatCurveKey(4, 2.5f, CurveInterpolation.Linear, 0, 0)], spread.FireGain);
        Assert.Equal((4, 12.0, true), (spread.FireGainSamples, spread.Maximum, spread.LinearRecovery));
        Assert.Equal((SpreadProfile.Default.Minimum, SpreadProfile.Default.ZoomScale, SpreadProfile.Default.PopSeconds), (spread.Minimum, spread.ZoomScale, spread.PopSeconds));
    }

    [Fact]
    public void A_firearm_kicks_as_the_profile_its_class_names()
    {
        byte[] profile = Block("FRecoilProfile", ("RecoilCurvePitch", Curve((0, 0), (5, 3))), ("YawProceduralRange", [.. BitConverter.GetBytes(-0.25), .. BitConverter.GetBytes(0.75)]),
            ("RecoverySpeed", BitConverter.GetBytes(-1.0)), ("SampleCount", BitConverter.GetBytes(5)));

        RecoilProfile recoil = Read(
            Blueprint(Weapon, FirearmScript, Block("UFirearmItem", ("RecoilProfile", BitConverter.GetBytes(FirstReference))), [Profile]),
            Asset(Profile, RecoilScript, Block("URecoilProfileDataAsset", ("Profile", profile)))).Recoil;

        Assert.Equal([0f, 3f], recoil.Pitch.Select(key => key.Value));
        Assert.Empty(recoil.Yaw);
        Assert.Equal((new RecoilRange(-0.25, 0.75), RecoilProfile.Default.PitchRange), (recoil.YawRange, recoil.PitchRange));
        Assert.Equal((-1.0, 5, RecoilProfile.Default.LerpSpeed), (recoil.RecoverySeconds, recoil.Samples, recoil.LerpSpeed));
    }

    [Fact]
    public void A_firearm_without_profiles_spreads_and_kicks_as_the_defaults()
    {
        FirearmDefinition firearm = Read(Blueprint(Weapon, FirearmScript));

        Assert.Same(SpreadProfile.Default, firearm.Spread);
        Assert.Same(RecoilProfile.Default, firearm.Recoil);
    }

    [Theory]
    [InlineData(false, 2, 1.0)]
    [InlineData(true, 0, WeaponItemDefaults.UpgradedBurnRatio)]
    [InlineData(true, 2, WeaponItemDefaults.UpgradedQualityBurnRatio)]
    public void An_upgraded_variation_burns_at_a_rate_of_its_own(bool upgraded, int quality, double ratio)
    {
        Dictionary<string, object> asset = new() { ["bIsUpgradedVariation"] = upgraded, ["BaseQualityLevel"] = quality };

        FirearmDefinition firearm = Read(asset, Blueprint(Weapon, FirearmScript, Block("UFirearmItem", ("BaseBurnRate", BitConverter.GetBytes(0.25)))));

        Assert.Equal((0.25 * ratio, quality), (firearm.BurnRate, firearm.BaseQuality));
    }

    [Fact]
    public void A_launcher_gets_the_flight_of_its_projectile_and_no_critical_multiplier()
    {
        byte[] movement = [.. Block(ItemAssetSchemas.ProjectileMovement, (ItemAssetSchemas.ProjectileGravityScale, BitConverter.GetBytes(0.25f))), .. Trailer()];
        FirearmDefinition launcher = Read(
            Blueprint(Weapon, LauncherScript, Block("UAntiArcLauncher",
                ("BaseFirePower", BitConverter.GetBytes(6000.0)), ("BulletRadius", BitConverter.GetBytes(12.0)), ("NonArcImpactDamage", BitConverter.GetBytes(35.0)),
                ("NonArcImpactProjectile", BitConverter.GetBytes(FirstReference)), ("ProjectileOverride", BitConverter.GetBytes(FirstReference))), [Projectile]),
            Blueprint(Projectile, ProjectileScript, child: ("ProjectileMovement", 1, ItemAssetSchemas.ProjectileMovementClass, movement)));

        Assert.Equal(new LaunchedProjectile(6000, 0.25, 12, WeaponItemDefaults.LaunchedMaxRange, 35, $"{Projectile}.BP_Projectile_C"), launcher.Projectile!.Launched);
        Assert.Equal(1, launcher.Damage.CriticalMultiplier);
    }

    [Fact]
    public void A_launched_projectile_without_a_movement_component_is_refused() =>
        Assert.Contains("no movement component", Assert.Throws<InvalidDataException>(() => Read(
            Blueprint(Weapon, LauncherScript, Block("UAntiArcLauncher", ("ProjectileOverride", BitConverter.GetBytes(FirstReference))), [Projectile]),
            Blueprint(Projectile, ProjectileScript))).Message, StringComparison.Ordinal);

    [Fact]
    public void An_incendiary_projectile_gives_its_effect_and_the_item_it_leaves()
    {
        FirearmProjectile projectile = ReadProjectile(
            Blueprint(Projectile, ProjectileScript, Block("AModifiedProjectileBase",
                ("ImpactEffects", ImpactEffect()), ("TaggingTime", BitConverter.GetBytes(1.5)), ("ImpactWorldItem", BitConverter.GetBytes(FirstReference - 2))),
                [Effect, HitTargetScript, Fire]),
            Blueprint(Fire, WorldItemScript));

        Assert.Equal($"{Projectile}.BP_Projectile_C", projectile.ProjectileClass);
        Assert.Equal(new ProjectileEffect($"{Effect}.GE_Impact_C", 0, null), Assert.Single(projectile.Effects));
        Assert.Equal(($"{Fire}.BP_Fire_C", 1.5, null), (projectile.ImpactItem, projectile.TaggingSeconds, projectile.Launched));
    }

    [Fact]
    public void An_explosive_effect_reaches_a_sphere()
    {
        FirearmProjectile projectile = ReadProjectile(
            Blueprint(Projectile, ProjectileScript, Block("AModifiedProjectileBase", ("ImpactEffects", ImpactEffect(45))), [Effect, Sphere], [ExplosiveTag]),
            Blueprint(Sphere, SphereScript, Block("UPioneerSphereTargetType", ("Radius", BitConverter.GetBytes(350f)))));

        ProjectileEffect effect = Assert.Single(projectile.Effects);
        Assert.Equal(($"{Effect}.GE_Impact_C", 45.0), (effect.EffectClass, effect.ExplosiveDamage));
        Assert.Equal(($"{Sphere}.TT_Blast_C", 350.0, ArcExplosionDefaults.Occluded), (effect.Area!.TargetClass, effect.Area.Radius, effect.Area.Occluded));
        Assert.Empty(effect.Area.Falloff);
        Assert.Null(projectile.ImpactItem);
    }

    [Fact]
    public void An_effect_with_a_tag_that_is_not_read_is_refused() =>
        Assert.Contains("an effect Attribute.Damage.Shock, which is not read", Assert.Throws<InvalidDataException>(() => ReadProjectile(
            Blueprint(Projectile, ProjectileScript, Block("AModifiedProjectileBase", ("ImpactEffects", ImpactEffect(45))), [Effect, HitTargetScript],
                ["Attribute.Damage.Shock"]))).Message, StringComparison.Ordinal);

    [Fact]
    public void An_effect_on_targets_that_are_not_read_is_refused() =>
        Assert.Contains("is no sphere", Assert.Throws<InvalidDataException>(() => ReadProjectile(
            Blueprint(Projectile, ProjectileScript, Block("AModifiedProjectileBase", ("ImpactEffects", ImpactEffect())), [Effect, Sphere]),
            Blueprint(Sphere, HitTargetScript))).Message, StringComparison.Ordinal);

    [Fact]
    public void Each_quality_level_changes_what_the_quality_set_gives_it()
    {
        float[] levels = [0, 1.5f, 2.8f];
        byte[] numbers = [.. PropertyBlocks.Header(0), .. BitConverter.GetBytes(levels.Length), .. levels.SelectMany(BitConverter.GetBytes)];
        FunctionBytes number = FunctionBytes.Call(FirstReference - 1, FunctionBytes.Of(ScriptToken.InstanceVariable, FunctionBytes.Field(FunctionName(LevelsMember))),
            FunctionBytes.Local(FunctionName("WeaponQuality")));
        FirearmDefinition firearm = Read(
            Blueprint(Weapon, FirearmScript, Block("UFirearmItem", ("FixedWeaponQuailitySet", BitConverter.GetBytes(FirstReference))), [QualitySet]),
            Blueprint(QualitySet, QualitySetScript, numbers, [AddFunction, LevelFunction], s_functionNames, Function("ModifyAttributes", WeaponStat.PhysicalDamage, number),
                (1, [.. Member(ArrayProperty, LevelsMember, 16), .. Member(FloatProperty, LevelsMember, sizeof(float))])));

        Assert.Equal(WeaponModifierReader.QualityLevels, firearm.Qualities.Count);
        Assert.Equal([0, 1, 1, 0], firearm.Qualities.Select(level => level.Stats.Count));
        Assert.Equal(new WeaponStatModifier(1.5, 1, 1), firearm.Qualities[1].Stats[WeaponStat.PhysicalDamage]);
        Assert.Equal(new WeaponStatModifier(2.8, 1, 1), firearm.Qualities[2].Stats[WeaponStat.PhysicalDamage]);
    }

    [Fact]
    public void Built_in_upgrades_give_what_their_mods_change_less_those_without_a_mod()
    {
        byte[] upgrades = [.. BitConverter.GetBytes(2), .. BitConverter.GetBytes(FirstReference), .. BitConverter.GetBytes(FirstReference - 1)];
        FirearmDefinition firearm = Read(
            Blueprint(Weapon, FirearmScript, Block("UFirearmItem", ("AppliedItemUpgrades", upgrades)), [EmptyUpgrade, Upgrade]),
            UpgradeNode(EmptyUpgrade, null),
            UpgradeNode(Upgrade, Mod),
            Magazine(Mod));

        Assert.Equal(new WeaponStatModifier(10, 1, 1), Assert.Single(firearm.Upgrades).Stats[WeaponStat.ClipSize]);
    }

    [Fact]
    public void A_mod_runs_the_function_of_its_class_or_its_parents_and_changes_nothing_without_one()
    {
        Assert.Equal(new WeaponStatModifier(10, 1, 1), ReadMod(Magazine(Mod)).Stats[WeaponStat.ClipSize]);
        Assert.Equal(new WeaponStatModifier(10, 1, 1), ReadMod(Blueprint(Mod, ModBase), Magazine(ModBase)).Stats[WeaponStat.ClipSize]);
        Assert.Same(WeaponModifiers.None, ReadMod(Blueprint(Mod, ModScript)));
    }

    /// <summary>The projectile of a firearm that names the class of the first of <paramref name="packages"/>.</summary>
    private static FirearmProjectile ReadProjectile(params CookedPackage[] packages) => Read(
        [
            Blueprint(Weapon, FirearmScript, Block("UFirearmItem", ("ProjectileOverride", BitConverter.GetBytes(FirstReference))), [Projectile]), .. packages,
            Blueprint(Effect, GameplayEffectSchemas.GameplayEffectClass),
        ]).Projectile!;

    /// <summary>What the mod class <see cref="Mod"/> of <paramref name="packages"/> changes.</summary>
    private static WeaponModifiers ReadMod(params CookedPackage[] packages)
    {
        ItemSources sources = Sources(packages);
        return new WeaponModifierReader(sources).Mod(new ItemClasses(sources, []).Get($"{Mod}.BP_Magazine_C"));
    }

    private static FirearmDefinition Read(params CookedPackage[] packages) => Read([], packages);

    /// <summary>The firearm class <see cref="Weapon"/> of <paramref name="packages"/>, as an item whose data asset sets <paramref name="asset"/>.</summary>
    private static FirearmDefinition Read(Dictionary<string, object> asset, params CookedPackage[] packages)
    {
        const string DataAsset = "/Game/Items/DA_Weapon";
        ItemSources sources = Sources(packages);
        ItemClasses classes = new(sources, []);
        ItemClass type = classes.Get($"{Weapon}.BP_Weapon_C");
        ItemDefinition row = new(0, "DA_Weapon", DataAsset, 1, 1, [], ItemCategory.Rifle, ItemRarity.Common, 1, 1, true, false, false, [], [], [], [], [], type.Path, 1, 1, 1, 1);
        ItemAsset item = new(new RegistryAsset("/Game/Items", DataAsset, "DA_Weapon", ItemAssetSchemas.ItemDataAssetClass, 0, 0), packages[0],
            new PropertyBag(EngineStructs.GameplayTag, asset), type, row, []);
        return Assert.Single(new FirearmReader(sources, classes, new InventoryStructures(sources, [item]), new WeaponModifierReader(sources)).Read([item]));
    }

    private static ItemSources Sources(CookedPackage[] packages)
    {
        PackageCache cache = new(packages.ToDictionary(package => package.Name, StringComparer.Ordinal).GetValueOrDefault,
            s_scripts.ToDictionary(PackageObjectIndex.FromScriptPath).GetValueOrDefault);
        return new ItemSources(cache, AssetRegistry.Parse(SyntheticLootScripts.EmptyRegistry()), ScriptLayouts.Current);
    }

    /// <summary>
    /// The one impact effect of a projectile, whose class is the first object the projectile's class refers to and whose target
    /// type is the second. With <paramref name="damage"/>, it gives the effect that much of the tag that is the first name of
    /// the package after its exports'.
    /// </summary>
    private static byte[] ImpactEffect(double? damage = null)
    {
        const int Tag = 3;
        (string, byte[]) type = ("GameplayEffect", BitConverter.GetBytes(FirstReference));
        byte[] effect = damage is { } magnitude
            ? Block("FGameplayEffectConfig", type, ("Modifiers",
                [
                    .. BitConverter.GetBytes(1),
                    .. Block("FSetByCallerConfig", ("SetByCaller", [.. PropertyBlocks.Header(0), .. PropertyBlocks.Name(Tag)]), ("Magnitude", BitConverter.GetBytes(magnitude))),
                ]))
            : Block("FGameplayEffectConfig", type);
        return
            [.. BitConverter.GetBytes(1), .. Block("FPioneerTargetedWithByCallerEffect", ("TargetType", BitConverter.GetBytes(FirstReference - 1)), ("DamageEffect", effect))];
    }

    /// <summary>A mod class whose function adds ten rounds to the magazine.</summary>
    private static CookedPackage Magazine(string path) =>
        Blueprint(path, ModScript, null, [AddFunction], s_functionNames, Function("ModifyWeaponAttributes", WeaponStat.ClipSize, FunctionBytes.Float(10)));

    /// <summary>An upgrade asset, which names the mod class of the package <paramref name="mod"/>, if any.</summary>
    private static CookedPackage UpgradeNode(string path, string? mod)
    {
        byte[] block = mod is null ? PropertyBlocks.Header() : Block("UItemUpgradeNodeData", ("WeaponMod", BitConverter.GetBytes(-1)));
        return CookedPackage.Parse(SyntheticArchives.Package(path,
            [(ShortName(path), PackageObjectIndex.Null, PackageObjectIndex.FromScriptPath(UpgradeScript), ClassHash, [.. block, .. Trailer()])],
            importedPackages: mod is null ? null : [mod], importedHashes: [ClassHash], imports: mod is null ? null : [Import(0, 0)]));
    }

    /// <summary>A data asset of the script class <paramref name="script"/> with the property block <paramref name="block"/>.</summary>
    private static CookedPackage Asset(string path, string script, byte[] block) => CookedPackage.Parse(SyntheticArchives.Package(path,
        [(ShortName(path), PackageObjectIndex.Null, PackageObjectIndex.FromScriptPath(script), ClassHash, [.. block, .. Trailer()])]));

    /// <summary>A curve member with linear keys of its own.</summary>
    private static byte[] Curve(params (float Time, float Value)[] keys) => Block(EngineStructs.RuntimeFloatCurve, ("EditorCurveData", Block(EngineStructs.RichCurve, ("Keys",
    [
        .. BitConverter.GetBytes(keys.Length),
        .. keys.SelectMany(key => (byte[])[0, 0, 0, .. BitConverter.GetBytes(key.Time), .. BitConverter.GetBytes(key.Value), .. new byte[16]]),
    ]))));

    /// <summary>
    /// The function <paramref name="name"/> of a class with the names <see cref="s_functionNames"/> whose first reference is
    /// <see cref="AddFunction"/>: it adds <paramref name="number"/> to <paramref name="stat"/> and returns the modifiers.
    /// </summary>
    private static (string Name, int Outer, string Class, byte[] Payload) Function(string name, WeaponStat stat, FunctionBytes number)
    {
        int stats = FunctionName("Stats"), member = FunctionName(stat.ToString()), result = FunctionName("ReturnValue");
        return (name, 0, FunctionClass, FunctionBytes.Export([],
        [
            FunctionBytes.Of(ScriptToken.Let, FunctionBytes.Field(member), FunctionBytes.Member(stats, member),
                FunctionBytes.Call(FirstReference, FunctionBytes.Member(stats, member), number)),
            FunctionBytes.Of(ScriptToken.Let, FunctionBytes.Field(result), FunctionBytes.Of(ScriptToken.LocalOutVariable, FunctionBytes.Field(result)), FunctionBytes.Local(stats)),
            .. FunctionBytes.End,
        ]));
    }

    /// <summary>The name-map index of a name of <see cref="s_functionNames"/>, after the names of the package and its three exports.</summary>
    private static int FunctionName(string name) => 4 + Array.IndexOf(s_functionNames, name);

    /// <summary>
    /// A Blueprint class deriving from <paramref name="super"/>, a script class or another Blueprint class's package. Its class
    /// default stores <paramref name="defaults"/>, which refer to <paramref name="references"/> (script objects, or the packages
    /// of Blueprint classes) from <see cref="FirstReference"/> down. <paramref name="child"/> is a further export in the class
    /// (outer 0) or in its default object (outer 1), <paramref name="declared"/> the members the class adds.
    /// </summary>
    private static CookedPackage Blueprint(string path, string super, byte[]? defaults = null, string[]? references = null, string[]? names = null,
        (string Name, int Outer, string Class, byte[] Payload)? child = null, (int Count, byte[] Members) declared = default)
    {
        string name = ShortName(path);
        string[] objects = [super, .. references ?? []];
        string[] imported = [.. objects.Where(IsPackage)];
        List<(string, PackageObjectIndex, PackageObjectIndex, ulong, byte[])> exports =
        [
            ($"{name}_C", PackageObjectIndex.Null, PackageObjectIndex.FromScriptPath(GeneratedClass), ClassHash, ClassBlock(declared.Count, declared.Members ?? [])),
            ($"Default__{name}_C", PackageObjectIndex.Null, PackageObjectIndex.FromExport(0), DefaultObjectHash, [.. defaults ?? PropertyBlocks.Header(), .. Trailer()]),
        ];
        if (child is { } own)
        {
            exports.Add((own.Name, PackageObjectIndex.FromExport(own.Outer), PackageObjectIndex.FromScriptPath(own.Class), 0, own.Payload));
        }

        PackageObjectIndex parent = Link(super);
        return CookedPackage.Parse(SyntheticArchives.Package(path, exports, importedPackages: imported, importedHashes: [ClassHash, DefaultObjectHash],
            imports: [.. objects.Select(Link)], extraNames: names,
            templates: IsPackage(super) ? new Dictionary<int, PackageObjectIndex> { [1] = Import(0, 1) } : null,
            supers: new Dictionary<int, PackageObjectIndex> { [0] = parent }));

        PackageObjectIndex Link(string target) => IsPackage(target) ? Import(Array.IndexOf(imported, target), 0) : PackageObjectIndex.FromScriptPath(target);

        static bool IsPackage(string target) => target.StartsWith("/Game/", StringComparison.Ordinal);
    }

    /// <summary>The import of the export with public export hash number <paramref name="hash"/> of imported package <paramref name="package"/>.</summary>
    private static PackageObjectIndex Import(int package, int hash) => new(((ulong)PackageObjectKind.PackageImport << 62) | ((ulong)package << 32) | (uint)hash);

    private static byte[] Block(string type, params (string Name, byte[] Value)[] members) => Block(s_schemas.Of(type), members);

    /// <summary>A property block storing <paramref name="members"/>, in any order.</summary>
    private static byte[] Block(StructSchema schema, params (string Name, byte[] Value)[] members)
    {
        (int Index, byte[] Value)[] stored = [.. members.Select(member => (IndexOf(schema, member.Name), member.Value)).OrderBy(member => member.Item1)];
        return [.. PropertyBlocks.Header([.. stored.Select(member => member.Index)]), .. stored.SelectMany(member => member.Value)];
    }

    private static int IndexOf(StructSchema schema, string member) => Enumerable.Range(0, schema.ChainLength).First(i => schema.At(i).Field?.Name == member);

    private static byte[] Trailer() => new byte[4];

    /// <summary>A class export: its own properties, the super class (the first import), no children, then its members.</summary>
    private static byte[] ClassBlock(int count, byte[] members) =>
        [.. PropertyBlocks.Header(), 0, 0, 0, 0, .. BitConverter.GetBytes(-1), .. BitConverter.GetBytes(0), .. BitConverter.GetBytes(count), .. members, .. new byte[8]];

    /// <summary>A declared member of a class with a function, up to what its type adds.</summary>
    private static byte[] Member(string type, string name, int size) =>
    [
        .. PropertyBlocks.Name(FunctionName(type)), .. PropertyBlocks.Name(FunctionName(name)), .. BitConverter.GetBytes(0), .. BitConverter.GetBytes(1),
        .. BitConverter.GetBytes(size), .. BitConverter.GetBytes(0UL), 0, 0, .. PropertyBlocks.Name(FunctionName(None)), 0,
    ];

    private static string ShortName(string path) => path[(path.LastIndexOf('/') + 1)..];
}
