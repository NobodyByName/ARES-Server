using System.Collections.Immutable;
using Ares.Common.GameData;
using Ares.GameDataExtract.Enemies.Abilities;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Enemies;

/// <summary>The rams of ARC classes (see <see cref="ArcRamReader"/>).</summary>
/// <param name="Sets">The rams of each class that has any, ordered by class path (ordinal).</param>
/// <param name="Skipped">The rams the reader does not support, by class path (ordinal) and id.</param>
internal sealed record ArcRamData(ImmutableArray<ArcRamSet> Sets, ImmutableArray<SkippedArcCapability> Skipped);

/// <summary>
/// Reads the rams of ARC classes: the capabilities whose ability derives from the ram ability script. The times come from
/// the capability's state machine (see <see cref="TurretStateMachineReader"/>), the rest from the ability, and the damage
/// from the one of its effects that deals any (see <see cref="DamageEffectReader"/>). Values no object stores take
/// <see cref="ArcRamDefaults"/>. A ram that leaves fire on the ground or hurts those it passes is left out and listed with
/// the reason.
/// </summary>
internal sealed class ArcRamReader
{
    private const string RamAbility = "UMoveToAbilityAsRam";
    private const string Effects = "Effects";
    private const string Near = "ProximityTargetEffects";
    private const string Force = "ForceStrength";

    private readonly ItemSources _sources;
    private readonly ArcBlueprints _blueprints;
    private readonly ArcCapabilityReader _capabilities;
    private readonly TurretStateMachineReader _stateMachines;
    private readonly DamageEffectReader _effects;

    /// <summary>A reader over <paramref name="sources"/>.</summary>
    public ArcRamReader(ItemSources sources)
    {
        _sources = sources;
        _blueprints = new ArcBlueprints(sources);
        _capabilities = new ArcCapabilityReader(sources);
        _stateMachines = new TurretStateMachineReader(sources);
        _effects = new DamageEffectReader(sources);
    }

    /// <summary>The rams of each of <paramref name="arcs"/>, with parts from the damage models <paramref name="models"/> (by class path).</summary>
    /// <exception cref="InvalidDataException">An ARC has no damage model or its data is malformed.</exception>
    public ArcRamData Read(IEnumerable<ArchetypeClass> arcs, IReadOnlyDictionary<string, ArcDamageModel> models)
    {
        List<ArcRamSet> sets = [];
        List<SkippedArcCapability> skipped = [];
        foreach (ArchetypeClass arc in arcs.OrderBy(arc => arc.Class, StringComparer.Ordinal))
        {
            ArcDamageModel model = models.GetValueOrDefault(arc.Class) ?? throw new InvalidDataException($"{arc.Class} has no damage model");
            List<ArcRam> rams = [];
            foreach (ArcCapability capability in _capabilities.Read(model).Where(capability => capability.AbilityScript is { } script && _sources.Derives(script, RamAbility)))
            {
                try
                {
                    rams.Add(Ram(capability));
                }
                catch (UnsupportedCapabilityException unsupported)
                {
                    skipped.Add(new SkippedArcCapability(capability.ArcClass, capability.Id, capability.Name, unsupported.Message));
                }
            }

            if (rams.Count > 0)
            {
                sets.Add(new ArcRamSet(arc.Class, rams));
            }
        }

        return new ArcRamData([.. sets], [.. skipped]);
    }

    /// <summary>The ram of <paramref name="capability"/>, whose ability rams.</summary>
    /// <exception cref="UnsupportedCapabilityException">It has settings this reader does not read.</exception>
    /// <exception cref="InvalidDataException">Its data is malformed.</exception>
    internal ArcRam Ram(ArcCapability capability)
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
        if (ability.Contains("ScorchEffect"))
        {
            throw new UnsupportedCapabilityException($"{abilityClass.Path} leaves something on the ground");
        }

        // One that hits nothing has effects nobody gets.
        bool hits = ability.Get("bApplyKnockbacks", ArcRamDefaults.Hits);
        double burns = Number("ProximityEffectsRadius", -1);
        (string effect, IReadOnlyList<ArcAttackDamage> damage, bool bySpeed) = burns > 0 && !hits ? ("", [], false) : Damage(abilityClass, defaults);
        return new ArcRam(
            capability.Id,
            capability.Name,
            capability.PartIds,
            capability.RequiredIntactness,
            machineClass.Path,
            ArcDamageModelReader.Number(machine.Values, TurretStateMachineReader.WindUpTime, 0),
            ArcDamageModelReader.Number(machine.Values, TurretStateMachineReader.ReadyTime, 0),
            ArcDamageModelReader.Number(machine.Values, TurretStateMachineReader.WindDownTime, 0),
            abilityClass.Path,
            Number("ExtrapolateTargetLocationByMeters", ArcRamDefaults.OvershootMeters) * 100,
            Number("MaxTime", ArcRamDefaults.MaxSeconds),
            Number("TargetTrackingVelocity", ArcRamDefaults.TrackingSpeed),
            Number("MaxTurnDegrees", ArcRamDefaults.MaxTurnDegrees),
            hits,
            Number("ApplicationRadius", ArcRamDefaults.Reach),
            Number("LookAheadTime", ArcRamDefaults.LookAheadSeconds),
            BlastPushReader.Strength(ability, Force, ArcRamDefaults.Force),
            Number("MininumSpeedToDoRamming", ArcRamDefaults.MinSpeed),
            effect,
            damage,
            bySpeed)
        {
            Burn = burns > 0 ? new ArcRamBurn(burns, Burning(abilityClass, defaults)) : null,
        };

        double Number(string member, double otherwise) => ArcDamageModelReader.Number(ability, member, otherwise);
    }

    // The one effect everyone near it gets.
    private string Burning(ExportRef abilityClass, ExportRef defaults) =>
        _blueprints.ScriptHolder(defaults, Near) is ({ } holder, { } package) && holder.Get<object[]>(Near, []) is [ObjectReference reference]
            && _sources.Packages.Reference(package, reference.Value) is { } effect
            ? effect.Path
            : throw new UnsupportedCapabilityException($"{abilityClass.Path} does not have one effect for those near it");

    // The one of the ability's effects that deals damage. The others are script effects, which only mark whom it hit.
    private (string Effect, IReadOnlyList<ArcAttackDamage> Damage, bool BySpeed) Damage(ExportRef abilityClass, ExportRef defaults)
    {
        if (_blueprints.ScriptHolder(defaults, Effects) is not ({ } holder, { } package))
        {
            throw new UnsupportedCapabilityException($"{abilityClass.Path} has no effects");
        }

        ExportRef[] dealing = [.. holder.Get<object[]>(Effects, []).Cast<ObjectReference>().Select(reference => _sources.Packages.Reference(package, reference.Value)).OfType<ExportRef>()];
        if (dealing.Length != 1)
        {
            throw new UnsupportedCapabilityException($"{abilityClass.Path} has {dealing.Length} damage effects, expected one");
        }

        (ArcAttackDamage[] damage, bool bySpeed) = _effects.ReadAtSpeed(dealing[0]);
        return (dealing[0].Path, damage, bySpeed);
    }
}
