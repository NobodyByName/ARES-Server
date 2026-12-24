using Ares.Common.Game.Enemies;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>The raid's ARCs that crawl, jump at their target and hold on to it (<see cref="ArcPounce"/>).</summary>
public sealed partial class WorldArcs
{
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
        ground is ArcCrawling crawling && movement is ArcCrawlingProfile { Gravity: var gravity } && arc.Crawler is { } abilities && _builds[arc].Profile.Pounce is { } profile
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
                    pounce.Update(now, arc, new ArcSituation(Dead: true, [], InCombat: false, default), [], Grabs);
                }

                continue;
            }

            pounce.Update(now, arc, SituationOf(arc), pounce.Runs ? players ??= Players?.Invoke() ?? [] : [], Grabs);
        }
    }
}
