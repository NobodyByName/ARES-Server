using Ares.Common.GameData;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Enemies;

namespace Ares.GameDataExtract.Enemies.Abilities;

/// <summary>
/// Reads the weapons whose ability derives from the homing missile ability script: salvos of missiles that find their target by
/// themselves. The state machine takes one of two salvos by how many targets the ARC has (<see cref="TurretModeReader.ReadCrowd"/>).
/// How a missile flies comes from its Blueprint and its movement component, else <see cref="ArcHomingDefaults"/>; what it does
/// where it hits comes from <see cref="ShellReader"/>.
/// </summary>
/// <param name="sources">The game's assets.</param>
internal sealed class HomingReader(ItemSources sources) : IArcAbilityReader
{
    private const string HomingAbility = "UHomingMissileProjectileAbility";
    private const string MissileScript = "ADelayedHomingMissileWorldItem";
    private const string MissileClass = "WorldItemClass";
    private const string Movement = "MissileMovementComponent";

    private static readonly string[] s_launcherSockets = ["Dispenser", "Launcher"];

    private readonly ArcBlueprints _blueprints = new(sources);
    private readonly ArcBalancing _balancing = new(sources);
    private readonly ShellReader _shells = new(sources);
    private readonly TurretModeReader _modes = new(sources);
    private readonly TraceProjectileReader _weapons = new(sources);

    /// <inheritdoc/>
    public bool Reads(ArcCapability capability) => capability.AbilityScript is { } script && sources.Derives(script, HomingAbility);

    /// <inheritdoc/>
    public ArcWeapon Read(ArcCapability capability, ArcDamageModel model) =>
        Weapon(capability, _balancing.Damage(capability, model), launcher => Muzzles(capability, model, launcher));

    /// <summary>The weapon of <paramref name="capability"/>, whose ability fires homing missiles.</summary>
    /// <param name="capability">The capability.</param>
    /// <param name="damage">The damage its launcher deals.</param>
    /// <param name="muzzles">The places a launcher fires from, by its part.</param>
    /// <exception cref="UnsupportedCapabilityException">It has settings this reader does not read.</exception>
    /// <exception cref="InvalidDataException">Its data is malformed.</exception>
    internal ArcWeapon Weapon(ArcCapability capability, ArcAttackDamage damage, Func<int, IReadOnlyList<ArcMuzzle>> muzzles)
    {
        if (capability.PartIds is not [var launcher])
        {
            throw new UnsupportedCapabilityException($"it has {capability.PartIds.Count} parts, expected one launcher");
        }

        ExportRef abilityClass = capability.Ability ?? throw new ArgumentException("The capability grants no ability", nameof(capability));
        ExportRef machineClass = capability.StateMachine ?? throw new UnsupportedCapabilityException("it has no Blueprint state machine");
        TurretCrowd modes = _modes.ReadCrowd(machineClass) ?? throw new UnsupportedCapabilityException($"{machineClass.Path} does not choose by its number of targets");
        ExportRef defaults = ArcBlueprints.ClassDefault(abilityClass);
        PropertyBag values = _blueprints.ScriptMembers(defaults);
        double speed = Number(values, "MuzzleSpeed", ArcWeaponDefaults.MuzzleSpeed);
        if (values.Get("bRandomizeMuzzleSpeed", false) || values.Get("bForceFireInWeaponDirectionExact", false) || Number(values, "LaunchPitchUpDegrees", 0) != 0 || speed <= 0)
        {
            throw new UnsupportedCapabilityException($"{abilityClass.Path} launches its missiles in another way");
        }

        if (_blueprints.ScriptHolder(defaults, MissileClass) is not ({ } holder, { } package))
        {
            throw new UnsupportedCapabilityException($"{abilityClass.Path} names no missile");
        }

        ExportRef missile = _shells.Resolve(package, holder.Get<ObjectReference>(MissileClass), MissileClass);
        if (sources.Layouts.NameOf(_blueprints.ScriptClass(missile), "A") is not { } script || !sources.Derives(script, MissileScript))
        {
            throw new UnsupportedCapabilityException($"{missile.Path} is no missile that locks on after its highest point");
        }

        ShellBlast blast = _shells.Blast(missile);
        if (blast.HurtsOwner)
        {
            throw new UnsupportedCapabilityException($"{missile.Path} hurts the ARC that fires it");
        }

        ExportRef effect = blast.Effect ?? (_blueprints.ScriptHolder(defaults, "ImpactEffects") is ({ } impacts, { } from)
            ? _shells.Provided(abilityClass, impacts, from)
            : throw new UnsupportedCapabilityException($"{abilityClass.Path} gives its missiles no effect to apply"));
        PropertyBag few = _blueprints.ScriptMembers(modes.Few);
        PropertyBag many = _blueprints.ScriptMembers(modes.Many);
        PropertyBag flight = _blueprints.ScriptMembers(_blueprints.Component(missile, Movement) ?? throw new UnsupportedCapabilityException($"{missile.Path} has no {Movement}"));
        IReadOnlyList<ArcMuzzle> places = muzzles(launcher);
        return new ArcWeapon(
            capability.Id,
            capability.Name,
            capability.PartIds,
            capability.RequiredIntactness,
            capability.RequireTargetToStart,
            machineClass.Path,
            Number(few, TurretStateMachineReader.WindUpTime, 0),
            Number(few, TurretStateMachineReader.WindDownTime, 0),
            LockBeforeActivation: false,
            Pattern(few),
            new ArcProjectileAbility(
                abilityClass.Path,
                missile.Path,
                [effect.Path],
                speed,
                ArcWeaponDefaults.MissileLifetime,
                Number(flight, "ModifiedGravity", ArcHomingDefaults.GravityScale),
                PredictTargetMovement: false,
                Number(values, "PredictionWeight", ArcHomingDefaults.PredictionWeight),
                values.Get("bOnlyPredictMovementWithSight", ArcWeaponDefaults.OnlyPredictMovementWithSight),
                Number(values, "MaxMuzzleDeviationAngleDeg", ArcWeaponDefaults.MaxMuzzleDeviationDegrees),
                Number(values, "SpawnLocationOutOffset", ArcWeaponDefaults.SpawnLocationOutOffset),
                values.Get("MuzzleSocketName", ArcWeaponDefaults.MuzzleSocketName)),
            _shells.Damage(missile, effect, damage, blast.Carried),
            [places[0]])
        {
            Crowded = new ArcCrowdMode(modes.Targets, Number(many, TurretStateMachineReader.WindUpTime, 0), Number(many, TurretStateMachineReader.WindDownTime, 0), Pattern(many)),
            Missile = new ArcMissile(blast.Area) { Homing = Homing(missile, values, flight, places) },
        };
    }

    private ArcHoming Homing(ExportRef missile, PropertyBag ability, PropertyBag flight, IReadOnlyList<ArcMuzzle> muzzles)
    {
        PropertyBag own = _blueprints.ScriptMembers(ArcBlueprints.ClassDefault(missile));
        if (!own.Get("bLockInAfterApex", true) || !own.Get("bUseTracesForLockIn", true) || Number(own, "RandomLockInDelayRange", 0) != 0 || Number(own, "TargetOffsetRadius", 0) != 0)
        {
            throw new UnsupportedCapabilityException($"{missile.Path} locks on in another way");
        }

        return new ArcHoming(
            muzzles,
            Number(ability, "AngularTiltTowardsTarget", ArcHomingDefaults.TiltDegrees),
            Number(ability, "MaxRandomAngularOffset", ArcHomingDefaults.SpreadDegrees),
            ability.Get("bUtilityRequireOutdoor", ArcHomingDefaults.NeedsOpenSky),
            Number(flight, "AccelerationMagnitude", ArcHomingDefaults.Acceleration),
            Number(flight, "ReachedTargetDistance", ArcHomingDefaults.ReachedDistance),
            Number(own, "MinLockInDelay", ArcHomingDefaults.LockSeconds),
            Number(own, "LockInMaxSpeed", ArcHomingDefaults.LockSpeed),
            Number(own, "LockInAcceleration", ArcHomingDefaults.LockAcceleration),
            Number(own, "MinDistanceToGroundBeforeLockIn", ArcHomingDefaults.LockHeight),
            Number(own, "MinDistanceZToTargetBeforeLockIn", ArcHomingDefaults.LockHeightOverTarget),
            Number(own, "FinalApproachLockTime", ArcHomingDefaults.FinalSeconds));
    }

    private ArcMuzzle[] Muzzles(ArcCapability capability, ArcDamageModel model, int launcher)
    {
        (ExportRef Mesh, IReadOnlyList<SkeletalSocket> Sockets) style = _weapons.Style(_blueprints.Export(capability.ArcClass));
        return [.. Launching(style.Sockets, model).Select(place => TraceProjectileReader.Muzzle(model, place.PartId, place.Socket, style) with { PartId = launcher })];
    }

    /// <summary>
    /// The sockets a launcher may fire from, by name, each with the part whose bone it is on. The launcher is a static mesh of its
    /// own with no socket the game data names, so these are all that are named like one. They fire as long as the launcher is
    /// whole, whatever bone they are on.
    /// </summary>
    /// <param name="sockets">The sockets of the ARC's mesh and skeleton.</param>
    /// <param name="model">Its parts.</param>
    /// <returns>The sockets' names and parts.</returns>
    /// <exception cref="UnsupportedCapabilityException">It has none.</exception>
    internal static IReadOnlyList<(string Socket, int PartId)> Launching(IReadOnlyList<SkeletalSocket> sockets, ArcDamageModel model)
    {
        Dictionary<string, int> parts = model.Parts.ToDictionary(static part => part.Bone, static part => part.PartId, StringComparer.Ordinal);
        (string Socket, int PartId)[] places =
        [
            .. sockets
                .Where(socket => parts.ContainsKey(socket.Bone) && s_launcherSockets.Any(name => socket.Name.Contains(name, StringComparison.Ordinal)))
                .OrderBy(static socket => socket.Name, StringComparer.Ordinal)
                .Select(socket => (socket.Name, parts[socket.Bone])),
        ];
        return places.Length > 0 ? places : throw new UnsupportedCapabilityException($"none of its {sockets.Count} sockets is one of a launcher");
    }

    private static double Number(PropertyBag values, string member, double otherwise) => ArcDamageModelReader.Number(values, member, otherwise);

    private static ArcActivationPattern Pattern(PropertyBag turret) =>
        TraceProjectileReader.Pattern(turret.Get<PropertyBag?>(TurretStateMachineReader.ActivationPatternData, null));
}
