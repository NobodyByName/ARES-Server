using Ares.Common.GameData;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Enemies;

namespace Ares.GameDataExtract.Enemies.Abilities;

/// <summary>
/// Reads the weapons whose ability derives from the lobbed projectile ability script: a rain of grenades. Its state machine
/// takes one of two turrets by how many targets the ARC has (<see cref="TurretModeReader.ReadCrowd"/>), and each of them
/// spreads its later grenades. How it aims comes from the ability, else <see cref="ArcLobDefaults"/>; what a grenade does where it
/// hits comes from <see cref="ShellReader"/>.
/// </summary>
/// <param name="sources">The game's assets.</param>
internal sealed class LobReader(ItemSources sources) : IArcAbilityReader
{
    private const string LobAbility = "ULobbedProjectileAbility";
    private const string GrenadeClass = "WorldItemClass";
    private const string TargetingSetting = "TargetingSetting";
    private const string Dispersion = "AdditiveDispersionPerShot2D";
    private const string MinDistance = "MinimumDistance";

    private readonly ArcBlueprints _blueprints = new(sources);
    private readonly ArcBalancing _balancing = new(sources);
    private readonly ShellReader _shells = new(sources);
    private readonly TurretModeReader _modes = new(sources);
    private readonly TraceProjectileReader _weapons = new(sources);

    /// <inheritdoc/>
    public bool Reads(ArcCapability capability) => capability.AbilityScript is { } script && sources.Derives(script, LobAbility);

    /// <inheritdoc/>
    public ArcWeapon Read(ArcCapability capability, ArcDamageModel model)
    {
        ExportRef abilityClass = capability.Ability ?? throw new ArgumentException("The capability grants no ability", nameof(capability));
        ExportRef machineClass = capability.StateMachine ?? throw new UnsupportedCapabilityException("it has no Blueprint state machine");
        TurretCrowd modes = _modes.ReadCrowd(machineClass) ?? throw new UnsupportedCapabilityException($"{machineClass.Path} does not choose by its number of targets");
        ExportRef defaults = ArcBlueprints.ClassDefault(abilityClass);
        PropertyBag values = _blueprints.ScriptMembers(defaults);
        if (values.Get("bUseTurretAngleAsBase", false) || Number("DistanceDispersion2D", 0) > 0)
        {
            throw new UnsupportedCapabilityException($"{abilityClass.Path} aims by its gun's angle or spreads its grenades by distance");
        }

        if (_blueprints.ScriptHolder(defaults, GrenadeClass) is not ({ } holder, { } package))
        {
            throw new UnsupportedCapabilityException($"{abilityClass.Path} names no grenade");
        }

        ExportRef grenade = _shells.Resolve(package, holder.Get<ObjectReference>(GrenadeClass), GrenadeClass);
        ShellBlast blast = _shells.Blast(grenade);
        ExportRef effect = blast.Effect ?? (_blueprints.ScriptHolder(defaults, "ImpactEffects") is ({ } impacts, { } from)
            ? _shells.Provided(abilityClass, impacts, from)
            : throw new UnsupportedCapabilityException($"{abilityClass.Path} gives its grenades no effect to apply"));
        (double perShot, double nearest) = Spread(modes.Few);
        if ((perShot, nearest) != Spread(modes.Many))
        {
            throw new UnsupportedCapabilityException($"{machineClass.Path} spreads its grenades differently with more targets");
        }

        PropertyBag few = _blueprints.ScriptMembers(modes.Few);
        PropertyBag many = _blueprints.ScriptMembers(modes.Many);
        double steepest = Number("MaxAngle", ArcLobDefaults.MaxDegrees);
        int angles = values.Get("AmountOfFiringArcTests", ArcLobDefaults.AngleCount);
        (double fastest, double radius) = (Number("MaxSpeed", 0), Number("ProjectileRadius", 0));
        if (fastest <= 0 || radius <= 0 || angles < 2)
        {
            throw new UnsupportedCapabilityException($"{abilityClass.Path} gives its grenades no speed or radius, or fewer than two angles to try");
        }

        (ExportRef Mesh, IReadOnlyList<SkeletalSocket> Sockets) style = _weapons.Style(_blueprints.Export(capability.ArcClass));
        string socket = values.Get("MuzzleSocketName", ArcWeaponDefaults.MuzzleSocketName);
        return new ArcWeapon(
            capability.Id,
            capability.Name,
            capability.PartIds,
            capability.RequiredIntactness,
            capability.RequireTargetToStart,
            machineClass.Path,
            Seconds(few, TurretStateMachineReader.WindUpTime),
            Seconds(few, TurretStateMachineReader.WindDownTime),
            few.Get(TurretStateMachineReader.LockBeforeActivation, false),
            Pattern(few),
            new ArcProjectileAbility(
                abilityClass.Path,
                grenade.Path,
                [effect.Path],
                fastest,
                ArcWeaponDefaults.MissileLifetime,
                Number("ProjectileGravityScale", ArcWeaponDefaults.GravityScale),
                values.Get("bPredictTargetMovement", ArcWeaponDefaults.PredictTargetMovement),
                ArcLobDefaults.PredictionWeight,
                values.Get("bOnlyPredictMovementWithSight", ArcWeaponDefaults.OnlyPredictMovementWithSight),
                Number("MaxMuzzleDeviationAngleDeg", ArcWeaponDefaults.MaxMuzzleDeviationDegrees),
                Number("SpawnLocationOutOffset", ArcWeaponDefaults.SpawnLocationOutOffset),
                socket),
            _shells.Damage(grenade, effect, _balancing.Damage(capability, model), blast.Carried),
            capability.Mounts.Count > 0
                ? [.. capability.Mounts.Select(mount => TraceProjectileReader.Muzzle(model, mount.PartId, mount.Socket ?? socket, style))]
                : [.. capability.PartIds.Select(part => TraceProjectileReader.Muzzle(model, part, socket, style))])
        {
            Crowded = new ArcCrowdMode(modes.Targets, Seconds(many, TurretStateMachineReader.WindUpTime), Seconds(many, TurretStateMachineReader.WindDownTime), Pattern(many)),
            Mortar = new ArcMortar(
                blast.Area,
                blast.HurtsOwner,
                radius,
                ArcLobDefaults.Angles(Number("MinimumBaseAngle", ArcLobDefaults.MinDegrees), steepest, angles),
                steepest,
                RaisesForHeight: false,
                ArcLobDefaults.Traces,
                AimsGun: true,
                values.Get("bOverrideLocationWithLastKnown", ArcMortarDefaults.UsesLastKnown))
            {
                Lob = new ArcLob(
                    ArcLobDefaults.Angles(Number("MinimumBaseAngleIndoors", ArcLobDefaults.MinDegreesIndoors), steepest, angles),
                    Number("LowArcBias", 0),
                    ArcLobDefaults.LeadSpeed,
                    perShot,
                    nearest),
            },
        };

        double Number(string member, double otherwise) => ArcDamageModelReader.Number(values, member, otherwise);
    }

    private static double Seconds(PropertyBag turret, string member) => ArcDamageModelReader.Number(turret, member, 0);

    private static ArcActivationPattern Pattern(PropertyBag turret) =>
        TraceProjectileReader.Pattern(turret.Get<PropertyBag?>(TurretStateMachineReader.ActivationPatternData, null));

    // How much farther each later grenade of a turret may come down from its target, and how near to the ARC at the nearest.
    private (double PerShot, double Nearest) Spread(ExportRef turret)
    {
        if (_blueprints.ScriptHolder(turret, TargetingSetting) is not ({ } holder, { } package))
        {
            return (0, 0);
        }

        PropertyBag setting = _blueprints.ScriptMembers(_shells.Resolve(package, holder.Get<ObjectReference>(TargetingSetting), TargetingSetting));
        return setting.Contains(Dispersion)
            ? (ArcDamageModelReader.Number(setting, Dispersion, 0), ArcDamageModelReader.Number(setting, MinDistance, 0))
            : throw new UnsupportedCapabilityException($"{turret.Path} spreads its shots in another way");
    }
}
