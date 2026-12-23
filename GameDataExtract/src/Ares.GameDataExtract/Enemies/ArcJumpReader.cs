using System.Collections.Immutable;
using Ares.Common.GameData;
using Ares.GameDataExtract.Enemies.Abilities;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Enemies;

/// <summary>The jumps of ARC classes (see <see cref="ArcJumpReader"/>).</summary>
/// <param name="Sets">The jumps of each class that has any, ordered by class path (ordinal).</param>
/// <param name="Skipped">The jumps the reader does not support, by class path (ordinal) and id.</param>
internal sealed record ArcJumpData(ImmutableArray<ArcJumpSet> Sets, ImmutableArray<SkippedArcCapability> Skipped);

/// <summary>
/// Reads the jumps of ARC classes: the capabilities whose ability derives from the two-stage jump ability script. The times
/// come from the capability's state machine (see <see cref="TurretStateMachineReader"/>), the rest from the ability, and the
/// damage of the landing from its effects (see <see cref="DamageEffectReader"/>). Values no object stores take
/// <see cref="ArcJumpDefaults"/>.
/// </summary>
internal sealed class ArcJumpReader
{
    private const string JumpAbility = "UMultiStagedRocketJumpAbility";
    private const string FreeingAbility = "UMultiStagedRocketJumpAbilityAntiStuck";
    private const string HitEffects = "HitEffects";

    private readonly ItemSources _sources;
    private readonly ArcBlueprints _blueprints;
    private readonly ArcBalancing _balancing;
    private readonly ArcCapabilityReader _capabilities;
    private readonly TurretStateMachineReader _stateMachines;
    private readonly DamageEffectReader _effects;
    private readonly ArcExplosionReader _explosions;

    /// <summary>A reader over <paramref name="sources"/>.</summary>
    public ArcJumpReader(ItemSources sources)
    {
        _sources = sources;
        _blueprints = new ArcBlueprints(sources);
        _balancing = new ArcBalancing(sources);
        _capabilities = new ArcCapabilityReader(sources);
        _stateMachines = new TurretStateMachineReader(sources);
        _effects = new DamageEffectReader(sources);
        _explosions = new ArcExplosionReader(sources);
    }

    /// <summary>The jumps of each of <paramref name="arcs"/>, with parts from the damage models <paramref name="models"/> (by class path).</summary>
    /// <exception cref="InvalidDataException">An ARC has no damage model or its data is malformed.</exception>
    public ArcJumpData Read(IEnumerable<ArchetypeClass> arcs, IReadOnlyDictionary<string, ArcDamageModel> models)
    {
        List<ArcJumpSet> sets = [];
        List<SkippedArcCapability> skipped = [];
        foreach (ArchetypeClass arc in arcs.OrderBy(arc => arc.Class, StringComparer.Ordinal))
        {
            ArcDamageModel model = models.GetValueOrDefault(arc.Class) ?? throw new InvalidDataException($"{arc.Class} has no damage model");
            List<ArcJump> jumps = [];
            foreach (ArcCapability capability in _capabilities.Read(model).Where(capability => capability.AbilityScript is { } script && _sources.Derives(script, JumpAbility)))
            {
                try
                {
                    jumps.Add(Jump(capability, () => _balancing.Damage(capability, model)));
                }
                catch (UnsupportedCapabilityException unsupported)
                {
                    skipped.Add(new SkippedArcCapability(capability.ArcClass, capability.Id, capability.Name, unsupported.Message));
                }
            }

            if (jumps.Count > 0)
            {
                sets.Add(new ArcJumpSet(arc.Class, jumps));
            }
        }

        return new ArcJumpData([.. sets], [.. skipped]);
    }

    /// <summary>The jump of <paramref name="capability"/>, whose ability jumps.</summary>
    /// <param name="capability">The capability.</param>
    /// <param name="own">The damage its parts have themselves.</param>
    /// <exception cref="UnsupportedCapabilityException">It has settings this reader does not read.</exception>
    /// <exception cref="InvalidDataException">Its data is malformed.</exception>
    internal ArcJump Jump(ArcCapability capability, Func<ArcAttackDamage> own)
    {
        ExportRef abilityClass = capability.Ability ?? throw new ArgumentException("The capability grants no ability", nameof(capability));
        ExportRef machineClass = capability.StateMachine ?? throw new UnsupportedCapabilityException("it has no Blueprint state machine");
        if (!capability.CountsOnlyItsParts)
        {
            throw new UnsupportedCapabilityException("whether it works depends on parts other than its own");
        }

        PropertyBag machine = _stateMachines.ReadStart(machineClass).Values;
        ExportRef defaults = ArcBlueprints.ClassDefault(abilityClass);
        PropertyBag ability = _blueprints.ScriptMembers(defaults);
        (string[] effects, ArcAttackDamage[] damage) = _effects.ReadAll(_blueprints, defaults, HitEffects, own);
        IReadOnlyList<FloatCurveKey> airtime = Curve("DistToTargetToStage1_Airtime");
        return new ArcJump(
            capability.Id,
            capability.Name,
            capability.PartIds,
            capability.RequiredIntactness,
            machineClass.Path,
            ArcDamageModelReader.Number(machine, TurretStateMachineReader.WindUpTime, 0),
            ArcDamageModelReader.Number(machine, TurretStateMachineReader.ReadyTime, 0),
            ArcDamageModelReader.Number(machine, TurretStateMachineReader.WindDownTime, 0),
            abilityClass.Path,
            _sources.Derives(capability.AbilityScript!, FreeingAbility),
            Number("Stage1_HeightAboveTarget", ArcJumpDefaults.HeightAboveTarget),
            Number("Stage1_TargetLocationOffset", 0),
            Curve("Stage1_VerticalAngleToBehindOffset"),
            Number("MaxAllowedVerticalLaunchAngle", ArcJumpDefaults.MaxLaunchAngle),
            Number("MaxAllowedLaunchVelocity", ArcJumpDefaults.MaxLaunchSpeed),
            airtime.Count > 0 ? airtime : [new FloatCurveKey(0, (float)ArcJumpDefaults.AirtimeSeconds, CurveInterpolation.Linear, 0, 0)],
            Curve("AirtimeToPredictionTime"),
            Number("Stage2_GFactor", ArcJumpDefaults.FallFactor),
            ability.Get("RequiredCollisionForImpact", ArcJumpDefaults.Contacts),
            effects,
            damage,
            new BlastArea(abilityClass.Path, Number("LandingSphereTraceRadius", ArcJumpDefaults.LandingRadius),
                ability.Get("bHasDamageFalloff", false) ? _explosions.Falloff(defaults, "DamageFalloff") : ArcExplosionReader.EvenFalloff, Occluded: true))
        {
            Push = BlastPushReader.Landing(ability, Number("LandingSphereTraceRadius", ArcJumpDefaults.LandingRadius)),
        };

        double Number(string member, double otherwise) => ArcDamageModelReader.Number(ability, member, otherwise);

        IReadOnlyList<FloatCurveKey> Curve(string member) => ability.Get<PropertyBag?>(member, null) is { } curve ? Keys(abilityClass, member, curve) : [];
    }

    private static FloatCurveKey[] Keys(ExportRef ability, string member, PropertyBag curve) =>
        curve.Get("ExternalCurve", new ObjectReference(0)).Value == 0
            ? [.. (curve.Get<PropertyBag?>("EditorCurveData", null)?.Get<object[]>("Keys", []) ?? []).Cast<FloatCurveKey>()]
            : throw new UnsupportedCapabilityException($"{ability.Path} keeps its curve {member} in an asset");
}
