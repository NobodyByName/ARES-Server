using System.Globalization;
using Ares.Raid.World.Actors;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The bullet hits one player's client reports on its bullet proxy component. Calls are decoded and their hits resolved
/// against the raid's ARCs and the objects this client knows when received; they reach the raid's
/// <see cref="BulletHits"/> when the packet is committed. A call that does not decode is counted, never rejected.
/// </summary>
internal sealed class PlayerBullets
{
    private List<BulletHit> _hits = [];
    private List<string> _notes = [];
    private List<string> _raw = [];

    /// <summary>Hits on an ARC.</summary>
    public int ArcHits { get; private set; }

    /// <summary>Hits on another player's character.</summary>
    public int PlayerHits { get; private set; }

    /// <summary>Hits on anything else known (map geometry, static or known actors, breakables).</summary>
    public int WorldHits { get; private set; }

    /// <summary>Hits on a spawned actor this client was never given.</summary>
    public int UnresolvedHits { get; private set; }

    /// <summary>Bullet proxy calls that did not decode.</summary>
    public int Undecoded { get; private set; }

    /// <summary>A copy for speculative packet processing.</summary>
    /// <returns>The copy.</returns>
    public PlayerBullets Copy()
    {
        PlayerBullets copy = (PlayerBullets)MemberwiseClone();
        copy._hits = [.. _hits];
        copy._notes = [.. _notes];
        copy._raw = [.. _raw];
        return copy;
    }

    /// <summary>Decodes the calls of one block on the bullet proxy.</summary>
    /// <param name="raid">The raid.</param>
    /// <param name="shooter">The player's id.</param>
    /// <param name="content">The block.</param>
    /// <param name="read">Reads the block's calls (function fields and payloads).</param>
    /// <param name="known">Objects this client knows.</param>
    public void Receive(RaidWorld raid, long shooter, ActorContentBlock content, Func<ActorContentBlock, IReadOnlyList<(NetField Field, ActorFieldPayload Payload)>> read, IReadOnlySet<ulong> known)
    {
        _raw.Add($"{shooter} {content.PayloadBits}:{Convert.ToHexStringLower(content.Payload)}");
        IReadOnlyList<(NetField Field, ActorFieldPayload Payload)> calls;
        try
        {
            calls = read(content);
        }
        catch (InvalidPacketException error)
        {
            Fail(shooter, "?", error);
            return;
        }

        double now = raid.Clock();
        foreach ((NetField field, ActorFieldPayload payload) in calls)
        {
            if (!BulletProxyCall.IsDecoded(field.Name))
            {
                Fail(shooter, field.Name, new InvalidPacketException("not a hit call"));
                continue;
            }

            BulletProxyCall call;
            try
            {
                call = BulletProxyCall.Read(field.Name, payload);
            }
            catch (InvalidPacketException error)
            {
                Fail(shooter, field.Name, error);
                continue;
            }

            switch (call)
            {
                case BulletHitReport report:
                    foreach (HitResult hit in report.Hits)
                    {
                        Add(Resolve(raid, shooter, report, hit, known, now));
                    }

                    break;
                case BulletBreakReport broken:
                    WorldHits++;
                    _notes.Add(string.Create(CultureInfo.InvariantCulture,
                        $"{shooter} {broken.Function}: breakable 0x{broken.Breakable.NearestGuid:x} {broken.Breakable.Path} at {Describe(broken.Data.ImpactPoint)} from {Describe(broken.TraceStart)}"));
                    break;
            }
        }
    }

    /// <summary>Hands the received hits to the raid (the packet was accepted).</summary>
    /// <param name="hits">The raid's bullet hits.</param>
    public void Commit(BulletHits hits)
    {
        foreach (string raw in _raw)
        {
            hits.AddRaw(raw);
        }

        foreach (string note in _notes)
        {
            hits.AddNote(note);
        }

        foreach (BulletHit hit in _hits)
        {
            hits.Add(hit);
        }

        _raw.Clear();
        _notes.Clear();
        _hits.Clear();
    }

    private static BulletHit Resolve(RaidWorld raid, long shooter, BulletHitReport report, HitResult hit, IReadOnlySet<ulong> known, double now)
    {
        NetObjectReference actor = hit.HitObject.Actor;
        ulong guid = actor.ByPath ? 0 : actor.Guid;
        WorldArc? arc = guid == 0 ? null : raid.Arcs.All.FirstOrDefault(candidate => candidate.Guid == guid);
        long victim = 0;
        if (arc is null && guid != 0)
        {
            foreach (RaidPlayer other in raid.Players)
            {
                if (other.Id != shooter && raid.State.FindPlayer(other.Id) is { } world && world.Pawn == guid)
                {
                    victim = other.Id;
                    break;
                }
            }
        }

        BulletHitTarget target = arc is not null ? BulletHitTarget.Arc
            : victim != 0 ? BulletHitTarget.Player
            : guid == 0 || NetGuid.IsStatic(guid) || known.Contains(guid) ? BulletHitTarget.World
            : BulletHitTarget.Unresolved;
        Vector3D? location = report.Actors.FirstOrDefault(entry => entry.Actor == actor)?.Location;
        return new BulletHit(shooter, report.Function, report.Id, target, guid, arc, hit, report.RangeLeft, location, now, victim);
    }

    private void Add(BulletHit hit)
    {
        switch (hit.Target)
        {
            case BulletHitTarget.Arc:
                ArcHits++;
                break;
            case BulletHitTarget.Player:
                PlayerHits++;
                break;
            case BulletHitTarget.World:
                WorldHits++;
                break;
            default:
                UnresolvedHits++;
                break;
        }

        _hits.Add(hit);
    }

    private void Fail(long shooter, string function, InvalidPacketException error)
    {
        Undecoded++;
        _notes.Add($"{shooter} {function}: undecoded ({error.Message})");
    }

    private static string Describe(Vector3D location) => string.Create(CultureInfo.InvariantCulture, $"({location.X:0},{location.Y:0},{location.Z:0})");
}
