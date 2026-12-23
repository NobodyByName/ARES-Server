using System.Collections.Immutable;
using Ares.Common.GameData;
using Ares.GameDataExtract.Enemies.Abilities;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Enemies;

/// <summary>The shrapnel blasts of ARC classes (see <see cref="ArcShrapnelReader"/>).</summary>
/// <param name="Sets">The blasts of each class that has any, ordered by class path (ordinal).</param>
/// <param name="Skipped">The blasts the reader does not support, by class path (ordinal) and id.</param>
internal sealed record ArcShrapnelData(ImmutableArray<ArcShrapnelSet> Sets, ImmutableArray<SkippedArcCapability> Skipped);

/// <summary>
/// Reads the shrapnel blasts of ARC classes: the capabilities whose ability derives from the shrapnel blast ability script.
/// The times before and after come from the capability's state machine (see <see cref="TurretStateMachineReader"/>), the
/// waves and fragments from the ability, and the damage from the ARC's balancing entry (see
/// <see cref="TraceProjectileReader"/>), which the shockwave's effect may scale. Values no object stores take
/// <see cref="ArcShrapnelDefaults"/>.
/// </summary>
internal sealed class ArcShrapnelReader
{
    private const string ShrapnelAbility = "UPioneerShrapnelBlastProjectileAbility";
    private const string ShockwaveEffect = "ShockwaveDamageEffect";
    private const string Range = "ProjectileMaxRange";

    private readonly ItemSources _sources;
    private readonly ArcBlueprints _blueprints;
    private readonly ArcBalancing _balancing;
    private readonly ArcCapabilityReader _capabilities;
    private readonly ArcExplosionReader _explosions;
    private readonly TurretStateMachineReader _stateMachines;
    private readonly TraceProjectileReader _weapons;
    private readonly DamageEffectReader _effects;

    /// <summary>A reader over <paramref name="sources"/>.</summary>
    public ArcShrapnelReader(ItemSources sources)
    {
        _sources = sources;
        _blueprints = new ArcBlueprints(sources);
        _balancing = new ArcBalancing(sources);
        _capabilities = new ArcCapabilityReader(sources);
        _explosions = new ArcExplosionReader(sources);
        _stateMachines = new TurretStateMachineReader(sources);
        _weapons = new TraceProjectileReader(sources);
        _effects = new DamageEffectReader(sources);
    }

    /// <summary>The shrapnel blasts of each of <paramref name="arcs"/>, with parts from the damage models <paramref name="models"/> (by class path).</summary>
    /// <exception cref="InvalidDataException">An ARC has no damage model or its data is malformed.</exception>
    public ArcShrapnelData Read(IEnumerable<ArchetypeClass> arcs, IReadOnlyDictionary<string, ArcDamageModel> models)
    {
        List<ArcShrapnelSet> sets = [];
        List<SkippedArcCapability> skipped = [];
        foreach (ArchetypeClass arc in arcs.OrderBy(arc => arc.Class, StringComparer.Ordinal))
        {
            ArcDamageModel model = models.GetValueOrDefault(arc.Class) ?? throw new InvalidDataException($"{arc.Class} has no damage model");
            List<ArcShrapnel> blasts = [];
            foreach (ArcCapability capability in _capabilities.Read(model).Where(capability => capability.AbilityScript is { } script && _sources.Derives(script, ShrapnelAbility)))
            {
                try
                {
                    ArcAttackDamage damage = _balancing.Damage(capability, model);
                    ExportRef mesh = _weapons.Style(_blueprints.Export(capability.ArcClass)).Mesh;
                    blasts.Add(Blast(capability, damage, [.. capability.PartIds.Select(part => TraceProjectileReader.Middle(model.Parts[part], mesh))]));
                }
                catch (UnsupportedCapabilityException unsupported)
                {
                    skipped.Add(new SkippedArcCapability(capability.ArcClass, capability.Id, capability.Name, unsupported.Message));
                }
            }

            if (blasts.Count > 0)
            {
                sets.Add(new ArcShrapnelSet(arc.Class, blasts));
            }
        }

        return new ArcShrapnelData([.. sets], [.. skipped]);
    }

    /// <summary>The blast of <paramref name="capability"/>, whose ability throws shrapnel.</summary>
    /// <param name="capability">The capability.</param>
    /// <param name="damage">The damage its parts deal.</param>
    /// <param name="muzzles">Where its parts throw from.</param>
    /// <exception cref="UnsupportedCapabilityException">It has settings this reader does not read.</exception>
    /// <exception cref="InvalidDataException">Its data is malformed.</exception>
    internal ArcShrapnel Blast(ArcCapability capability, ArcAttackDamage damage, IReadOnlyList<ArcMuzzle> muzzles)
    {
        ExportRef abilityClass = capability.Ability ?? throw new ArgumentException("The capability grants no ability", nameof(capability));
        ExportRef machineClass = capability.StateMachine ?? throw new UnsupportedCapabilityException("it has no Blueprint state machine");
        if (!capability.CountsOnlyItsParts)
        {
            throw new UnsupportedCapabilityException("whether it works depends on parts other than its own");
        }

        TimedStateMachine machine = _stateMachines.ReadStart(machineClass);
        if (machine.IsTurret)
        {
            throw new UnsupportedCapabilityException($"{machineClass.Path} starts in a turret");
        }

        ExportRef defaults = ArcBlueprints.ClassDefault(abilityClass);
        PropertyBag ability = _blueprints.ScriptMembers(defaults);
        if (_blueprints.ScriptHolder(defaults, ShockwaveEffect) is not ({ } holder, { } package)
            || _sources.Packages.Reference(package, holder.Get<ObjectReference>(ShockwaveEffect).Value) is not { } effect)
        {
            throw new UnsupportedCapabilityException($"{abilityClass.Path} has no shockwave damage");
        }

        (string projectile, IReadOnlyList<string> effects) = _weapons.Projectile(abilityClass);
        PropertyBag? range = ability.Get<PropertyBag?>(Range, null);
        double speed = Number("MuzzleSpeed", ArcShrapnelDefaults.MuzzleSpeed);
        double longest = Bound("UpperBound", ArcShrapnelDefaults.MaxRange);
        double travel = Number("ProjectileTravelDistanceMultiplier", ArcShrapnelDefaults.TravelFactor);
        double waveSeconds = Number("TimeBetweenActivations", ArcShrapnelDefaults.WaveSeconds);
        ArcWeapon weapon = new(
            capability.Id,
            capability.Name,
            capability.PartIds,
            capability.RequiredIntactness,
            capability.RequireTargetToStart,
            machineClass.Path,
            ArcDamageModelReader.Number(machine.Values, TurretStateMachineReader.WindUpTime, 0),
            ArcDamageModelReader.Number(machine.Values, TurretStateMachineReader.WindDownTime, 0),
            LockBeforeActivation: false,
            new ArcActivationPattern(ArcActivationPatternKind.Burst, ability.Get("NumberOfWaves", ArcShrapnelDefaults.Waves), waveSeconds,
                ArcWeaponDefaults.TimeBetweenActivationsRandomness, ArcWeaponDefaults.DesiredPatternDuration, ArcWeaponDefaults.AddImmediateInitialBurst, ArcWeaponDefaults.BurstType),
            new ArcProjectileAbility(abilityClass.Path, projectile, effects, speed, longest * travel / speed, ArcShrapnelDefaults.GravityScale, PredictTargetMovement: true, 1,
                OnlyPredictMovementWithSight: false, 0, Number("SpawnLocationOutOffset", ArcShrapnelDefaults.SpawnLocationOutOffset), "", UseComplexBallistics: false),
            damage,
            muzzles);
        return new ArcShrapnel(
            weapon,
            ArcDamageModelReader.Number(machine.Values, TurretStateMachineReader.ReadyTime, 0),
            Number("InitialDelay", ArcShrapnelDefaults.DelaySeconds),
            ability.Get("NumberOfShotsperWave", ArcShrapnelDefaults.FragmentsPerWave),
            Bound("LowerBound", ArcShrapnelDefaults.MinRange),
            longest,
            travel,
            Number("DegreesPerFragment", ArcShrapnelDefaults.DegreesPerFragment),
            ability.Get("MaxAimedProjectilesPerTarget", ArcShrapnelDefaults.AimedPerTarget),
            Number("TargetBoxShrinkageFactor", ArcShrapnelDefaults.TargetShrinkage),
            new BlastArea(abilityClass.Path, Number("ShockwaveRadius", ArcShrapnelDefaults.ShockwaveRadius), _explosions.Falloff(defaults, "ForceFalloff"), Occluded: true) { ByExposure = true },
            effect.Path,
            _effects.Scale(effect, damage))
        {
            Push = BlastPushReader.Curve(ability, "ShockwaveForceMagnitudeCurve", Number("ShockwaveRadius", ArcShrapnelDefaults.ShockwaveRadius)),
        };

        double Number(string member, double otherwise) => ArcDamageModelReader.Number(ability, member, otherwise);

        double Bound(string side, double otherwise) => range?.Get<PropertyBag?>(side, null) is { } bound ? ArcDamageModelReader.Number(bound, "Value", otherwise) : otherwise;
    }
}
