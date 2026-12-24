using Ares.Common.GameData;
using Ares.GameDataExtract.Enemies;
using Ares.GameDataExtract.Enemies.Abilities;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Registry;
using Ares.GameDataExtract.Scripts;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;

namespace Ares.GameDataExtract.Tests;

/// <summary>
/// The homing missiles of an ARC with one launcher: its state machine takes one of two turrets by how many targets the ARC has, its
/// ability names the missile and the effect it applies, and the missile's Blueprint and movement component tell how it flies.
/// </summary>
public sealed class HomingReaderTests
{
    private const string Script = "/Script/Angelscript.";
    private const string MachineScript = Script + "CapabilityStateMachine";
    private const string AmountScript = Script + "AIAmountOfTargetsStateTransition";
    private const string AbilityScript = Script + "HomingMissileProjectileAbility";
    private const string MissileScript = Script + "DelayedHomingMissileWorldItem";
    private const string MovementScript = Script + "MissileMovementComponent";
    private const string DamageScript = Script + "DamageWorldItemComponent";
    private const string SphereScript = Script + "PioneerSphereTargetType";
    private const string CalculationScript = Script + "PioneerDamageCalculation";
    private const string EffectScript = GameplayEffectSchemas.GameplayEffectClass;
    private const string GeneratedClass = "/Script/SMSystem.SMBlueprintGeneratedClass";
    private const string ConduitStruct = "/Script/SMSystem.SMConduit";
    private const string MachineStruct = "/Script/SMSystem.SMStateMachine";
    private const string TransitionStruct = "/Script/SMSystem.SMTransition";
    private const string DoubleProperty = "DoubleProperty";
    private const string StructProperty = "StructProperty";
    private const string None = "None";

    private const string Graph = "/Game/CSM_Missiles";
    private const string Turret = "/Game/SM_Turret";
    private const string Ability = "/Game/GA_Missiles";
    private const string Missile = "/Game/BP_Missile";
    private const string Effect = "/Game/GE_Missile";
    private const string Sphere = "/Game/GETT_Missile";

    private const int Launcher = 7;

    // Chain index of an effect's executions.
    private const int ExecutionsMember = 7;

    private static readonly string[] s_times = [TurretStateMachineReader.WindUpTime, TurretStateMachineReader.WindDownTime];
    private static readonly ArcMuzzle[] s_muzzles = [new(Launcher, "Head_Dispenser_1", default), new(Launcher, "Head_Dispenser_2", default)];

    [Fact]
    public void The_two_salvos_come_from_the_state_machines_for_few_and_for_many_targets()
    {
        ArcWeapon weapon = Read();

        Assert.Equal((5, "Missiles", $"{Graph}.CSM_Missiles_C"), (weapon.CapabilityId, weapon.Name, weapon.StateMachineClass));
        Assert.Equal((2.0, 5.0), (weapon.WindUpSeconds, weapon.WindDownSeconds));
        Assert.Equal((ArcActivationPatternKind.Burst, 3, 0.75), Shots(weapon.Pattern));
        ArcCrowdMode crowded = weapon.Crowded!;
        Assert.Equal((4, 3.0, 6.0), (crowded.Targets, crowded.WindUpSeconds, crowded.WindDownSeconds));
        Assert.Equal((ArcActivationPatternKind.Burst, 6, 0.5), Shots(crowded.Pattern));
        return;

        static (ArcActivationPatternKind Kind, int Count, double Between) Shots(ArcActivationPattern pattern) =>
            (pattern.Kind, pattern.NumberOfActivations, pattern.TimeBetweenActivations);
    }

    [Fact]
    public void How_a_missile_flies_comes_from_its_ability_its_blueprint_and_its_movement_component()
    {
        ArcWeapon weapon = Read();

        Assert.Equal((12000.0, 2.0, $"{Missile}.BP_Missile_C"), (weapon.Ability.MuzzleSpeed, weapon.Ability.GravityScale, weapon.Ability.ProjectileClass));
        Assert.Equal(new ArcHoming(s_muzzles, 25, 7, false, 15000, 500, 0.3, 9000, 7000, 1100, 1300, 1.5), weapon.Missile!.Homing);
        Assert.Equal(s_muzzles[0], Assert.Single(weapon.Muzzles));
        Assert.Equal((350.0, true), (weapon.Missile.Area.Radius, weapon.Missile.Area.Occluded));
    }

    [Fact]
    public void What_the_blueprints_do_not_store_is_the_default_of_their_scripts()
    {
        ArcWeapon weapon = Read(stores: false);

        Assert.Equal((ArcWeaponDefaults.MuzzleSpeed, ArcHomingDefaults.GravityScale), (weapon.Ability.MuzzleSpeed, weapon.Ability.GravityScale));
        Assert.Equal(new ArcHoming(s_muzzles, ArcHomingDefaults.TiltDegrees, ArcHomingDefaults.SpreadDegrees, ArcHomingDefaults.NeedsOpenSky, ArcHomingDefaults.Acceleration,
            ArcHomingDefaults.ReachedDistance, ArcHomingDefaults.LockSeconds, ArcHomingDefaults.LockSpeed, ArcHomingDefaults.LockAcceleration, ArcHomingDefaults.LockHeight,
            ArcHomingDefaults.LockHeightOverTarget, ArcHomingDefaults.FinalSeconds), weapon.Missile!.Homing);
    }

    [Theory]
    [InlineData(GameplayModifierOperation.Override, 60)]
    [InlineData(GameplayModifierOperation.MultiplyAdditive, 1500)]
    public void The_effect_its_ability_gives_a_missile_sets_the_damage_or_multiplies_that_of_the_launcher(GameplayModifierOperation operation, double amount)
    {
        ArcWeapon weapon = Read(operation);

        Assert.Equal(new ArcAttackDamage(ArcDamageType.Explosive, amount), weapon.Damage);
        Assert.Equal($"{Effect}.GE_Missile_C", Assert.Single(weapon.Ability.DamageEffects));
    }

    [Theory]
    [InlineData("bRandomizeMuzzleSpeed", 1, "launches its missiles in another way")]
    [InlineData("LaunchPitchUpDegrees", 10, "launches its missiles in another way")]
    [InlineData("bLockInAfterApex", 0, "locks on in another way")]
    [InlineData("TargetOffsetRadius", 100, "locks on in another way")]
    [InlineData("bServer_CanDamageInstigator", 1, "hurts the ARC that fires it")]
    public void A_missile_that_works_in_another_way_is_not_supported(string member, double value, string reason) =>
        Assert.Contains(reason, Assert.Throws<UnsupportedCapabilityException>(() => Read(odd: (member, member[0] == 'b' ? [(byte)value] : BitConverter.GetBytes(value)))).Message,
            StringComparison.Ordinal);

    [Fact]
    public void Missiles_of_two_launchers_are_not_supported() =>
        Assert.Contains("2 parts", Assert.Throws<UnsupportedCapabilityException>(() => Read(parts: [Launcher, 8])).Message, StringComparison.Ordinal);

    [Fact]
    public void They_leave_from_the_sockets_named_like_a_launcher_on_any_bone_that_is_a_part()
    {
        ArcDamageModel model = new("/Game/Arc.Arc_C", 1, [Part(0, "Root"), Part(1, "Head")], [], [], CanFly: false);
        SkeletalSocket[] sockets =
        [
            new("Weapon_Launcher_Socket", "Root", default), new("Head_Dispenser_2", "Head", default), new("Muzzle", "Head", default),
            new("Head_Dispenser_1", "Head", default), new("Head_Dispenser_3", "Twist", default),
        ];

        Assert.Equal([("Head_Dispenser_1", 1), ("Head_Dispenser_2", 1), ("Weapon_Launcher_Socket", 0)], HomingReader.Launching(sockets, model));
        Assert.Throws<UnsupportedCapabilityException>(() => HomingReader.Launching([new SkeletalSocket("Muzzle", "Head", default)], model));
    }

    private static ArcDamagePart Part(int id, string bone) => new(id, bone, [], ArcResistanceGroup.Normal, id - 1, 20, false, false, false, false);

    // The weapon of a launcher that deals 25 damage itself, with one more member in the object that declares it.
    private static ArcWeapon Read(GameplayModifierOperation operation = GameplayModifierOperation.Override, bool stores = true, (string Name, byte[] Value)? odd = null, int[]? parts = null)
    {
        Dictionary<string, CookedPackage> packages = new(StringComparer.Ordinal)
        {
            [Graph] = GraphMachine(),
            [Turret] = TurretMachine(),
            [Ability] = Blueprint(Ability, "GA_Missiles", AbilityScript, [Import(0, 0), Import(1, 0)], [Missile, Effect], [],
                Members(Schema(AbilityScript), odd,
                [
                    ("WorldItemClass", BitConverter.GetBytes(-2)),
                    ("ImpactEffects", [.. BitConverter.GetBytes(1), .. PropertyBlocks.Header(1), .. BitConverter.GetBytes(-3)]),
                    .. stores
                        ? new[]
                        {
                            ("MuzzleSpeed", BitConverter.GetBytes(12000.0)), ("AngularTiltTowardsTarget", BitConverter.GetBytes(25.0)),
                            ("MaxRandomAngularOffset", BitConverter.GetBytes(7.0)), ("bUtilityRequireOutdoor", [0]),
                        }
                        : [],
                ])),
            [Missile] = MissileBlueprint(stores, odd),
            [Effect] = DamageEffect(operation),
            [Sphere] = Blueprint(Sphere, "GETT_Missile", SphereScript, [], [], [], Members(Schema(SphereScript), null, [("Radius", BitConverter.GetBytes(350f))])),
        };
        string[] scripts =
        [
            MachineScript, AmountScript, AbilityScript, MissileScript, MovementScript, DamageScript, SphereScript, CalculationScript, EffectScript, GeneratedClass,
            ConduitStruct, MachineStruct, TransitionStruct,
        ];
        PackageCache cache = new(packages.GetValueOrDefault, scripts.ToDictionary(PackageObjectIndex.FromScriptPath).GetValueOrDefault);
        HomingReader reader = new(new ItemSources(cache, AssetRegistry.Parse(SyntheticLootScripts.EmptyRegistry()), ScriptLayouts.Current));
        ArcCapability capability = new("/Game/Arc.Arc_C", 5, "Missiles", parts ?? [Launcher], 1, 1, true, Class(packages[Graph]), Class(packages[Ability]), "UHomingMissileProjectileAbility");
        Assert.True(reader.Reads(capability));
        return reader.Weapon(capability, new ArcAttackDamage(ArcDamageType.Explosive, 25), launcher => launcher == Launcher ? s_muzzles : []);
    }

    private static ExportRef Class(CookedPackage package) => new(package, package.Exports[0]);

    /// <summary>The missile, whose damage component is a template of the class and whose movement component is one of its default object.</summary>
    private static CookedPackage MissileBlueprint(bool stores, (string Name, byte[] Value)? odd)
    {
        (string, byte[])[] flight =
        [
            ("AccelerationMagnitude", BitConverter.GetBytes(15000.0)), ("ModifiedGravity", BitConverter.GetBytes(2.0)), ("ReachedTargetDistance", BitConverter.GetBytes(500.0)),
        ];
        (string, byte[])[] locks =
        [
            ("MinLockInDelay", BitConverter.GetBytes(0.3)), ("LockInMaxSpeed", BitConverter.GetBytes(9000.0)), ("LockInAcceleration", BitConverter.GetBytes(7000.0)),
            ("MinDistanceToGroundBeforeLockIn", BitConverter.GetBytes(1100.0)), ("MinDistanceZToTargetBeforeLockIn", BitConverter.GetBytes(1300.0)),
            ("FinalApproachLockTime", BitConverter.GetBytes(1.5)),
        ];
        return Blueprint(Missile, "BP_Missile", MissileScript, [Import(0, 0)], [Sphere],
            [
                // Its ability gives it its effect.
                ("Damage_GEN_VARIABLE", PackageObjectIndex.FromExport(0), Native(DamageScript), 0,
                    Members(Schema(DamageScript), odd, [("Server_TargetType", BitConverter.GetBytes(-2)), ("Server_InstigatorSource", [1])])),
                ("MissileMovementComponent", PackageObjectIndex.FromExport(1), Native(MovementScript), 0, Members(Schema(MovementScript), odd, stores ? flight : [])),
            ],
            Members(Schema(MissileScript), odd, stores ? locks : []));
    }

    /// <summary>An effect whose one execution sets explosive damage to 60, or multiplies it by that.</summary>
    private static CookedPackage DamageEffect(GameplayModifierOperation operation) =>
        Blueprint(Effect, "GE_Missile", EffectScript, [Native(CalculationScript)], [], [],
            [
                .. PropertyBlocks.Header(ExecutionsMember), .. BitConverter.GetBytes(1),
                .. PropertyBlocks.Header(0, 2), .. BitConverter.GetBytes(-2), .. BitConverter.GetBytes(1),
                .. PropertyBlocks.Header(0, 3, 4), .. PropertyBlocks.Header(0), .. PropertyBlocks.Header(0), .. PropertyBlocks.String("ExplosiveDamage"), (byte)operation,
                .. PropertyBlocks.Header(1), .. PropertyBlocks.Header(0), .. BitConverter.GetBytes(60f), .. Trailer(),
            ]);

    /// <summary>The turret both salvos run, which declares how long it winds up and down.</summary>
    private static CookedPackage TurretMachine()
    {
        string[] extra = [DoubleProperty, None, .. s_times];
        string[] names = [Turret, "SM_Turret_C", "Default__SM_Turret_C", .. extra];
        return CookedPackage.Parse(SyntheticArchives.Package(Turret,
            [
                ("SM_Turret_C", PackageObjectIndex.Null, Native(GeneratedClass), 1, ClassBlock(s_times.Length, [.. s_times.SelectMany(time => Member(names, DoubleProperty, time, sizeof(double)))])),
                ("Default__SM_Turret_C", PackageObjectIndex.Null, PackageObjectIndex.FromExport(0), 2, [.. PropertyBlocks.Header(), .. Trailer()]),
            ],
            imports: [Native(MachineScript)],
            extraNames: extra,
            supers: new Dictionary<int, PackageObjectIndex> { [0] = Native(MachineScript) }));
    }

    /// <summary>The capability's state machine: a conduit that leads to one salvo for up to three targets and to the other from four on.</summary>
    private static CookedPackage GraphMachine()
    {
        const string Few = "Few_Reference";
        const string Many = "Many_Reference";
        const string ToFew = "ToFew_Template";
        const string ToMany = "ToMany_Template";
        string[] exports = ["CSM_Missiles_C", "Default__CSM_Missiles_C", Few, Many, ToFew, ToMany];
        string[] nodes = ["Start", "FewNode", "ManyNode", "FewWay", "ManyWay"];
        string[] extra = [StructProperty, None, .. nodes];
        string[] names = [Graph, .. exports, .. extra];

        // The struct of each node, by its import.
        int[] structs = [-2, -3, -3, -4, -4];
        byte[] declared = [.. nodes.Zip(structs).SelectMany(node => (byte[])[.. Member(names, StructProperty, node.First, 1), .. BitConverter.GetBytes(node.Second)])];
        byte[] graph =
        [
            .. PropertyBlocks.Header([.. Enumerable.Range(0, nodes.Length)]),
            .. Node(ConduitStruct, [(StateMachineStructs.IsRootNode, [1]), (StateMachineStructs.Guid, Guid(1))]),
            .. Node(MachineStruct, [(StateMachineStructs.ReferencedTemplateName, Name(Few)), (StateMachineStructs.IsRootNode, [0]), (StateMachineStructs.Guid, Guid(2))]),
            .. Node(MachineStruct, [(StateMachineStructs.ReferencedTemplateName, Name(Many)), (StateMachineStructs.IsRootNode, [0]), (StateMachineStructs.Guid, Guid(3))]),
            .. Node(TransitionStruct, [(StateMachineStructs.FromGuid, Guid(1)), (StateMachineStructs.ToGuid, Guid(2)), (StateMachineStructs.TemplateName, Name(ToFew))]),
            .. Node(TransitionStruct, [(StateMachineStructs.FromGuid, Guid(1)), (StateMachineStructs.ToGuid, Guid(3)), (StateMachineStructs.TemplateName, Name(ToMany))]),
            .. Trailer(),
        ];
        return CookedPackage.Parse(SyntheticArchives.Package(Graph,
            [
                (exports[0], PackageObjectIndex.Null, Native(GeneratedClass), 1, ClassBlock(nodes.Length, declared)),
                (exports[1], PackageObjectIndex.Null, PackageObjectIndex.FromExport(0), 0, graph),
                (exports[2], PackageObjectIndex.FromExport(0), Import(0, 0), 0, Salvo(2, 5, 3, 0.75)),
                (exports[3], PackageObjectIndex.FromExport(0), Import(0, 0), 0, Salvo(3, 6, 6, 0.5)),
                (exports[4], PackageObjectIndex.FromExport(0), Native(AmountScript), 0, Members(Schema(AmountScript), null, [("MaxTargets", BitConverter.GetBytes(3))])),
                (exports[5], PackageObjectIndex.FromExport(0), Native(AmountScript), 0, Members(Schema(AmountScript), null, [("MinTargets", BitConverter.GetBytes(4))])),
            ],
            importedPackages: [Turret],
            importedHashes: [1, 2],
            imports: [Native(MachineScript), Native(ConduitStruct), Native(MachineStruct), Native(TransitionStruct)],
            extraNames: extra,
            templates: new Dictionary<int, PackageObjectIndex> { [2] = Import(0, 1), [3] = Import(0, 1) },
            supers: new Dictionary<int, PackageObjectIndex> { [0] = Native(MachineScript) }));

        byte[] Name(string name) => PropertyBlocks.Name(Array.IndexOf(names, name));

        static byte[] Guid(uint id) => [.. BitConverter.GetBytes(id), .. new byte[12]];

        static byte[] Node(string type, (string, byte[])[] members) => Block(StateMachineStructs.ByPath[type], members);
    }

    /// <summary>The template of a turret that winds up, activates its ability a number of times in one burst and winds down.</summary>
    private static byte[] Salvo(double windUp, double windDown, int count, double between)
    {
        StructSchema machine = Schema(MachineScript);
        int pattern = IndexOf(machine, TurretStateMachineReader.ActivationPatternData);
        return
        [
            // Its own two members come before those of the script.
            .. PropertyBlocks.Header(0, 1, s_times.Length + pattern), .. BitConverter.GetBytes(windUp), .. BitConverter.GetBytes(windDown),
            .. Block(machine.At(pattern).Field!.Type.Struct!,
            [
                ("ActivationPattern", [(byte)ArcActivationPatternKind.Burst]), ("NumberOfActivations", BitConverter.GetBytes(count)), ("TimeBetweenActivations", BitConverter.GetBytes(between)),
            ]),
            .. Trailer(),
        ];
    }

    /// <summary>
    /// A Blueprint class deriving from a script class, with class default block <paramref name="defaults"/> and more exports. Object
    /// reference -1 is its super class, -2 the first of <paramref name="imports"/>.
    /// </summary>
    private static CookedPackage Blueprint(string path, string name, string script, PackageObjectIndex[] imports, string[] imported,
        (string Name, PackageObjectIndex Outer, PackageObjectIndex Class, ulong PublicHash, byte[] Payload)[] more, byte[] defaults) =>
        CookedPackage.Parse(SyntheticArchives.Package(path,
            [
                ($"{name}_C", PackageObjectIndex.Null, Native(GeneratedClass), 1, ClassBlock(0, [])),
                ($"Default__{name}_C", PackageObjectIndex.Null, PackageObjectIndex.FromExport(0), 2, defaults),
                .. more,
            ],
            importedPackages: imported,
            importedHashes: [1],
            imports: [Native(script), .. imports],
            supers: new Dictionary<int, PackageObjectIndex> { [0] = Native(script) }));

    private static PackageObjectIndex Native(string path) => PackageObjectIndex.FromScriptPath(path);

    /// <summary>The import of the export with public export hash number <paramref name="hash"/> of imported package <paramref name="package"/>.</summary>
    private static PackageObjectIndex Import(int package, int hash) => new(((ulong)PackageObjectKind.PackageImport << 62) | ((ulong)package << 32) | (uint)hash);

    private static StructSchema Schema(string script) => ScriptLayouts.Current.Schemas(ItemAssetSchemas.Natives).ForPath(script)!;

    private static int IndexOf(StructSchema schema, string member) => Enumerable.Range(0, schema.ChainLength).First(i => schema.At(i).Field?.Name == member);

    /// <summary>An object's members, and <paramref name="odd"/> too when it has such a member.</summary>
    private static byte[] Members(StructSchema schema, (string Name, byte[] Value)? odd, (string Name, byte[] Value)[] members) =>
    [
        .. Block(schema, odd is { } more && Enumerable.Range(0, schema.ChainLength).Any(i => schema.At(i).Field?.Name == more.Name) ? [.. members, more] : members),
        .. Trailer(),
    ];

    private static byte[] Block(StructSchema schema, (string Name, byte[] Value)[] members)
    {
        (int Index, byte[] Value)[] stored = [.. members.Select(member => (IndexOf(schema, member.Name), member.Value)).OrderBy(member => member.Item1)];
        return [.. PropertyBlocks.Header([.. stored.Select(member => member.Index)]), .. stored.SelectMany(member => member.Value)];
    }

    private static byte[] Trailer() => new byte[4];

    /// <summary>A class export: its own properties, the super class (the first import), no children, then its members.</summary>
    private static byte[] ClassBlock(int count, byte[] members) =>
        [.. PropertyBlocks.Header(), 0, 0, 0, 0, .. BitConverter.GetBytes(-1), .. BitConverter.GetBytes(0), .. BitConverter.GetBytes(count), .. members, .. new byte[8]];

    /// <summary>A declared member up to what its type adds.</summary>
    private static byte[] Member(string[] names, string type, string name, int size) =>
    [
        .. PropertyBlocks.Name(Array.IndexOf(names, type)), .. PropertyBlocks.Name(Array.IndexOf(names, name)), .. BitConverter.GetBytes(0), .. BitConverter.GetBytes(1),
        .. BitConverter.GetBytes(size), .. BitConverter.GetBytes(0UL), 0, 0, .. PropertyBlocks.Name(Array.IndexOf(names, None)), 0,
    ];
}
