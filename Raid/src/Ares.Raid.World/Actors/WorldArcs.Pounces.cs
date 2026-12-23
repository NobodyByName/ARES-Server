using Ares.Common.Game.Enemies;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>The raid's ARCs that crawl, jump at their target and hold on to it (<see cref="ArcPounce"/>).</summary>
public sealed partial class WorldArcs
{
    /// <summary>When and how crawling ARCs jump; one without an entry only walks.</summary>
    public IReadOnlyDictionary<ArcClass, ArcPounceProfile>? Pounces { get; init; }

    /// <summary>The players ARCs can hold on to; without, they hold on to no one.</summary>
    public IArcGrabs? Grabs { get; init; }

    /// <summary>The player an ARC holds on to.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>The player's target component, 0 for none.</returns>
    public ulong HeldBy(WorldArc arc)
    {
        ArgumentNullException.ThrowIfNull(arc);
        return _motions[arc.Index].Pounce?.Held ?? 0;
    }

    // The pounce of a new ARC; none for one that does not crawl.
    private ArcPounce? PounceOf(ArcClass arc, ArcGround? ground, IArcMovement? movement, ArcFireLog log) =>
        ground is ArcCrawling crawling && movement is ArcCrawlingProfile { Gravity: var gravity } && arc.Crawler is { } abilities && Pounces?.GetValueOrDefault(arc) is { } profile
            ? new ArcPounce(abilities, profile, gravity, crawling, log)
            : null;

    // Moves the pounce of every crawling ARC on.
    private void Pounce(double now)
    {
        IReadOnlyList<ArcSensedPlayer>? players = null;
        for (int index = 0; index < _arcs.Count; index++)
        {
            ArcMotion motion = _motions[index];
            WorldArc arc = _arcs[index];
            if (motion.Pounce is not { } pounce)
            {
                continue;
            }

            if (arc.Destroyed || (motion.Dormant && !pounce.Runs))
            {
                if (pounce.Held != 0)
                {
                    pounce.Update(now, arc, new ArcPounceSituation(true, ArcAiState.Idle, 0, false, 0, default, default), [], Grabs);
                }

                continue;
            }

            ArcPerception perception = Perception(arc);
            Vector3D? target = perception.Alertness == ArcAiState.Combat ? perception.TargetLocation ?? perception.LastKnownLocation : null;
            pounce.Update(now, arc, new ArcPounceSituation(IsWreck(arc), perception.Alertness, target is null ? 0 : perception.Target, perception.TargetVisible,
                perception.LastKnownTime, target ?? default, perception.LastSeenVelocity ?? default), pounce.Runs ? players ??= Players?.Invoke() ?? [] : [], Grabs);
        }
    }
}
