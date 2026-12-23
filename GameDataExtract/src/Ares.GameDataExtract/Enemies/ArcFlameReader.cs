using System.Collections.Immutable;
using Ares.Common.GameData;
using Ares.GameDataExtract.Enemies.Abilities;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Enemies;

/// <summary>The flamethrowers of the ARCs and the flamethrower capabilities left out.</summary>
/// <param name="Sets">The flamethrowers of each ARC that has any, ordered by class path.</param>
/// <param name="Skipped">The flamethrower capabilities that are not supported.</param>
internal sealed record ArcFlameData(ImmutableArray<ArcFlameSet> Sets, ImmutableArray<SkippedArcCapability> Skipped);

/// <summary>
/// Reads the flamethrowers of ARCs: the capabilities whose ability derives from the steam ability script. The flame's
/// members come from the ability's class default along its archetype chain, the timing from every turret its state machine
/// refers to (they must wind up and down alike and differ in their patterns), or from the one state machine without a
/// pattern, and the muzzle as a weapon's (see <see cref="TraceProjectileReader"/>). A flame that does not store how it
/// grows has its full radius from the start.
/// </summary>
internal sealed class ArcFlameReader
{
    private const string SteamAbility = "USteamAbility";

    // The script default of MaxNumTracesPerActivation.
    private const int DefaultTraces = 1;

    private readonly ItemSources _sources;
    private readonly ArcBlueprints _blueprints;
    private readonly ArcCapabilityReader _capabilities;
    private readonly TurretStateMachineReader _stateMachines;
    private readonly TraceProjectileReader _weapons;

    /// <summary>A reader over <paramref name="sources"/>.</summary>
    public ArcFlameReader(ItemSources sources)
    {
        _sources = sources;
        _blueprints = new ArcBlueprints(sources);
        _capabilities = new ArcCapabilityReader(sources);
        _stateMachines = new TurretStateMachineReader(sources);
        _weapons = new TraceProjectileReader(sources);
    }

    /// <summary>The flamethrowers of <paramref name="arcs"/>.</summary>
    /// <param name="arcs">The ARC classes.</param>
    /// <param name="models">Their damage models by class path.</param>
    /// <returns>The flamethrowers and those left out.</returns>
    public ArcFlameData Read(IEnumerable<ArchetypeClass> arcs, IReadOnlyDictionary<string, ArcDamageModel> models)
    {
        List<ArcFlameSet> sets = [];
        List<SkippedArcCapability> skipped = [];
        foreach (ArchetypeClass arc in arcs.OrderBy(arc => arc.Class, StringComparer.Ordinal))
        {
            ArcDamageModel model = models.GetValueOrDefault(arc.Class) ?? throw new InvalidDataException($"{arc.Class} has no damage model");
            List<ArcFlame> flames = [];
            foreach (ArcCapability capability in _capabilities.Read(model).Where(capability => capability.AbilityScript is { } script && _sources.Derives(script, SteamAbility)))
            {
                try
                {
                    flames.Add(Flame(capability, model));
                }
                catch (UnsupportedCapabilityException unsupported)
                {
                    skipped.Add(new SkippedArcCapability(capability.ArcClass, capability.Id, capability.Name, unsupported.Message));
                }
            }

            if (flames.Count > 0)
            {
                sets.Add(new ArcFlameSet(arc.Class, flames));
            }
        }

        return new ArcFlameData([.. sets], [.. skipped]);
    }

    private ArcFlame Flame(ArcCapability capability, ArcDamageModel model)
    {
        ExportRef abilityClass = capability.Ability ?? throw new ArgumentException("The capability grants no ability", nameof(capability));
        ExportRef machineClass = capability.StateMachine ?? throw new UnsupportedCapabilityException("it has no Blueprint state machine");
        if (!capability.CountsOnlyItsParts)
        {
            throw new UnsupportedCapabilityException("whether it works depends on parts other than its own");
        }

        IReadOnlyList<TimedStateMachine> machines = _stateMachines.ReadAll(machineClass);
        (double WindUp, double WindDown)[] timings =
        [
            .. machines.Select(machine => (ArcDamageModelReader.Number(machine.Values, TurretStateMachineReader.WindUpTime, 0),
                ArcDamageModelReader.Number(machine.Values, TurretStateMachineReader.WindDownTime, 0))).Distinct(),
        ];
        if (timings.Length != 1)
        {
            throw new UnsupportedCapabilityException($"{machineClass.Path} refers to state machines with {timings.Length} different timings");
        }

        bool turret = machines[0].IsTurret;
        if (machines.Any(machine => machine.IsTurret != turret) || (!turret && machines.Count > 1))
        {
            throw new UnsupportedCapabilityException($"{machineClass.Path} chooses between state machines that are not all turrets");
        }

        ExportRef defaults = ArcBlueprints.ClassDefault(abilityClass);
        PropertyBag ability = _blueprints.ScriptMembers(defaults);
        if (_blueprints.ScriptHolder(defaults, "SteamEffect") is not ({ } holder, { } package)
            || _sources.Packages.Reference(package, holder.Get<ObjectReference>("SteamEffect").Value) is not { } effect)
        {
            throw new UnsupportedCapabilityException($"{abilityClass.Path} has no effect");
        }

        PropertyBag? gap = turret ? Required<PropertyBag>("TimeBetweenActivations") : null;
        double radius = Number("SteamRadius");
        bool grows = ability.Contains("SteamStartRadius") || ability.Contains("TimeToReachFullRadius");
        string socket = Required<string>("MuzzleSocketName");
        (ExportRef Mesh, IReadOnlyList<SkeletalSocket> Sockets) style = _weapons.Style(_blueprints.Export(capability.ArcClass));
        return new ArcFlame(
            capability.Id,
            capability.Name,
            capability.PartIds,
            capability.RequiredIntactness,
            capability.RequireTargetToStart,
            machineClass.Path,
            timings[0].WindUp,
            timings[0].WindDown,
            [
                .. machines.Where(machine => machine.IsTurret)
                    .Select(machine => TraceProjectileReader.Pattern(machine.Values.Get<PropertyBag?>(TurretStateMachineReader.ActivationPatternData, null)))
                    .OrderBy(pattern => pattern.DesiredPatternDuration),
            ],
            abilityClass.Path,
            effect.Path,
            Number("Duration"),
            Bound("LowerBound"),
            Bound("UpperBound"),
            ability.Get("bCancelWhenTargetIsOutOfRange", true),
            Number("SteamRange"),
            radius,
            grows ? Number("SteamStartRadius") : radius,
            grows ? Number("TimeToReachFullRadius") : 0,
            ability.Get("bIsSteamAffectedByGravity", false) ? Number("GravityScale") : 0,
            Number("EffectAverageTravelSpeed"),
            ability.Get("MaxNumTracesPerActivation", DefaultTraces),
            ArcDamageModelReader.Number(ability, "LineTraceStartOffset", 0),
            [.. capability.PartIds.Select(part => TraceProjectileReader.Muzzle(model, part, socket, style))]);

        // The other members' script defaults are not known, so each must be stored.
        T Required<T>(string member) => ability.Contains(member) ? ability.Get<T>(member) : throw new UnsupportedCapabilityException($"{abilityClass.Path} stores no {member}");

        double Number(string member) => ability.Contains(member) ? ArcDamageModelReader.Number(ability, member, 0) : throw new UnsupportedCapabilityException($"{abilityClass.Path} stores no {member}");

        double Bound(string side) => gap is null ? 0 : ArcDamageModelReader.Number(gap.Get<PropertyBag>(side), "Value", 0);
    }
}
