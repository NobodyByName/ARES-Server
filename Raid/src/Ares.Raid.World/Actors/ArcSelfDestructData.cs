using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>How ARCs blow themselves up.</summary>
/// <param name="Profiles">When each ARC that does so starts it.</param>
/// <param name="Explosions">The explosions of each ARC that has any, by its class path (game data).</param>
public sealed record ArcSelfDestructData(IReadOnlyDictionary<ArcClass, ArcSelfDestructProfile> Profiles, IReadOnlyDictionary<string, ArcExplosionSet> Explosions)
{
    /// <summary>How an ARC blows itself up: the first of its explosions whose state machine the server knows.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>The explosion and when it starts it, or null for an ARC that does not.</returns>
    public (ArcExplosion Explosion, ArcSelfDestructProfile Profile)? Of(ArcClass arc)
    {
        ArgumentNullException.ThrowIfNull(arc);
        return Profiles.TryGetValue(arc, out ArcSelfDestructProfile? profile) && Explosions.TryGetValue(arc.Class.Class, out ArcExplosionSet? set)
            && set.Explosions.FirstOrDefault(explosion => arc.TurretStates.ContainsKey(explosion.StateMachineClass)) is { } own
                ? (own, profile)
                : null;
    }
}
