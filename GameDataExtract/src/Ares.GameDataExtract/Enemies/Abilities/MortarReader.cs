using Ares.Common.GameData;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Enemies;

namespace Ares.GameDataExtract.Enemies.Abilities;

/// <summary>
/// Reads the weapons whose ability derives from the mortar ability script. The turret timing, the muzzles and the damage are
/// read as those of a weapon that fires bullets (see <see cref="TraceProjectileReader"/>); how it aims comes from the
/// ability's <c>Parameters</c>, else <see cref="ArcMortarDefaults"/>. <see cref="ShellReader"/> reads what a shell does where it
/// hits, or for one that bursts into grenades (<see cref="ScatterReader"/>) what each of those does.
/// </summary>
/// <param name="sources">The game's assets.</param>
internal sealed class MortarReader(ItemSources sources) : IArcAbilityReader
{
    private const string MortarAbility = "UMortarProjectileAbility";
    private const string Parameters = "Parameters";
    private const string ShellClass = "WorldItemClass";

    private readonly ArcBlueprints _blueprints = new(sources);
    private readonly ArcBalancing _balancing = new(sources);
    private readonly ShellReader _shells = new(sources);
    private readonly ScatterReader _scatters = new(sources);
    private readonly TurretStateMachineReader _stateMachines = new(sources);
    private readonly TraceProjectileReader _weapons = new(sources);

    /// <inheritdoc/>
    public bool Reads(ArcCapability capability) => capability.AbilityScript is { } script && sources.Derives(script, MortarAbility);

    /// <inheritdoc/>
    public ArcWeapon Read(ArcCapability capability, ArcDamageModel model)
    {
        (ExportRef Mesh, IReadOnlyList<SkeletalSocket> Sockets) style = _weapons.Style(_blueprints.Export(capability.ArcClass));
        return Weapon(capability, _balancing.Damage(capability, model), socket => [.. capability.PartIds.Select(part => TraceProjectileReader.Muzzle(model, part, socket, style))]);
    }

    /// <summary>The weapon of <paramref name="capability"/>, whose ability fires shells.</summary>
    /// <param name="capability">The capability.</param>
    /// <param name="damage">The damage its parts deal.</param>
    /// <param name="muzzles">The muzzles of its parts, by the name of the ability's muzzle socket.</param>
    /// <exception cref="UnsupportedCapabilityException">It has settings this reader does not read.</exception>
    /// <exception cref="InvalidDataException">Its data is malformed.</exception>
    internal ArcWeapon Weapon(ArcCapability capability, ArcAttackDamage damage, Func<string, IReadOnlyList<ArcMuzzle>> muzzles)
    {
        ExportRef abilityClass = capability.Ability ?? throw new ArgumentException("The capability grants no ability", nameof(capability));
        ExportRef machineClass = capability.StateMachine ?? throw new UnsupportedCapabilityException("it has no Blueprint state machine");
        if (_blueprints.ScriptHolder(ArcBlueprints.ClassDefault(abilityClass), Parameters) is not ({ } holder, { } package)
            || holder.Get<PropertyBag>(Parameters) is var values && !values.Contains(ShellClass))
        {
            throw new UnsupportedCapabilityException($"{abilityClass.Path} names no shell");
        }

        ExportRef shell = _shells.Resolve(package, values.Get<ObjectReference>(ShellClass), ShellClass);
        bool aims = values.Get("bAimWithWeapon", ArcMortarDefaults.AimsGun);
        double aside = Number("MaxDegreesFromWeaponForward", ArcMortarDefaults.MaxGunDegrees);
        if (aims ? aside >= 0 : aside < 0 || !values.Get("bFreeInPitch", false))
        {
            throw new UnsupportedCapabilityException($"{abilityClass.Path} neither turns its gun to its launch nor fires to the side of it at any pitch");
        }

        TurretTiming timing = _stateMachines.ReadTiming(machineClass);
        (ArcScatter Scatter, ExportRef Grenade)? burst = _scatters.Read(shell);
        ExportRef exploding = burst?.Grenade ?? shell;
        ShellBlast blast = _shells.Blast(exploding);

        // Whether a shell hands the effect of its ability on to its grenades is not known.
        ExportRef effect = blast.Effect ?? (burst is null ? _shells.Provided(abilityClass, values, package)
            : throw new UnsupportedCapabilityException($"{exploding.Path} applies the effect of what fired it, which came from a shell"));
        string socket = values.Get("MuzzleSocketName", ArcMortarDefaults.MuzzleSocketName);
        return new ArcWeapon(
            capability.Id,
            capability.Name,
            capability.PartIds,
            capability.RequiredIntactness,
            capability.RequireTargetToStart,
            machineClass.Path,
            timing.WindUpSeconds,
            timing.WindDownSeconds,
            timing.Locks,
            TraceProjectileReader.Pattern(timing.Pattern),
            new ArcProjectileAbility(
                abilityClass.Path,
                shell.Path,
                [effect.Path],
                Number("ProjectileMaxSpeed", ArcMortarDefaults.MaxSpeed),
                ArcWeaponDefaults.MissileLifetime,
                Number("ProjectileWorldGravityScale", ArcMortarDefaults.GravityScale),
                PredictTargetMovement: true,
                Number("VelocityPredictionMultiplier", ArcMortarDefaults.PredictionWeight),
                values.Get("bOnlyPredictVelocityWithSight", ArcMortarDefaults.OnlyPredictWithSight),
                aims ? ArcMortarDefaults.AimedDegrees : aside,
                Number("MuzzleForwardOffset", ArcMortarDefaults.MuzzleForwardOffset),
                socket),
            _shells.Damage(exploding, effect, damage, blast.Carried),
            muzzles(socket))
        {
            Mortar = new ArcMortar(
                blast.Area,
                blast.HurtsOwner,
                Number("ProjectileRadius", ArcMortarDefaults.ShellRadius),
                values.Contains("FiringAnglesSorted") ? [.. values.Get<object[]>("FiringAnglesSorted").Select(angle => Convert.ToDouble(angle, null))] : ArcMortarDefaults.Angles,
                Number("MaxAllowedAngle", ArcMortarDefaults.MaxDegrees),
                values.Get("bIncreaseAngleByTargetsAngle", ArcMortarDefaults.RaisesForHeight),
                values.Get("NumAllowedTracesPerTrajectory", ArcMortarDefaults.Traces),
                aims,
                values.Get("bOverrideLocationWithLastKnown", ArcMortarDefaults.UsesLastKnown))
            {
                Scatter = burst?.Scatter,
            },
        };

        double Number(string member, double otherwise) => ArcDamageModelReader.Number(values, member, otherwise);
    }
}
