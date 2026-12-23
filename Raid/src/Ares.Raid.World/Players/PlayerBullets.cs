using System.Globalization;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Inventory;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The bullet hits one player's client reports on its bullet proxy component. Calls are decoded and their hits resolved
/// against the raid's ARCs and the objects this client knows when received; they reach the raid's
/// <see cref="BulletHits"/> once the shot they come from is known, which its input may only tell a little later. A hit no
/// shot explains does nothing, and a call that does not decode is counted, never rejected.
/// </summary>
internal sealed class PlayerBullets
{
    /// <summary>Seconds a report waits for its shot.</summary>
    private const double MostWaited = 1;

    /// <summary>Reports that wait for their shot at most: more than a gun fires meanwhile.</summary>
    private const int MostWaiting = 128;

    private List<Report> _reports = [];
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
        copy._reports = [.. _reports];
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
                    BulletHit[] hits = [.. report.Hits.Select(hit => Resolve(raid, shooter, report, hit, known, now))];
                    foreach (BulletHit hit in hits)
                    {
                        Count(hit);
                    }

                    _reports.Add(new Report(shooter, report.Id, hits, now));
                    break;
                case BulletBreakReport broken:
                    WorldHits++;
                    _notes.Add(string.Create(CultureInfo.InvariantCulture,
                        $"{shooter} {broken.Function}: breakable 0x{broken.Breakable.NearestGuid:x} {broken.Breakable.Path} at {Describe(broken.Data.ImpactPoint)} from {Describe(broken.TraceStart)}"));
                    break;
            }
        }
    }

    /// <summary>
    /// Hands the hits of the shots the raid knows to it (the packet was accepted, its weapon inputs applied); the others
    /// wait.
    /// </summary>
    /// <param name="hits">The raid's bullet hits.</param>
    /// <param name="weapons">The player's weapons, which know the shots.</param>
    /// <param name="received">The newest input frame that has arrived, which the weapons may only reach with a later packet.</param>
    /// <param name="now">The raid clock, in seconds.</param>
    public void Commit(BulletHits hits, RaidWeapons weapons, uint received, double now)
    {
        foreach (string raw in _raw)
        {
            hits.AddRaw(raw);
        }

        foreach (string note in _notes)
        {
            hits.AddNote(note);
        }

        _raw.Clear();
        _notes.Clear();
        if (_reports.Count == 0)
        {
            return;
        }

        List<Report> waiting = [];
        foreach (Report report in _reports.Select(arrived => arrived with { Received = arrived.Received ?? received }))
        {
            if (weapons.Report(report.Projectile, report.Received ?? received) is { } shot)
            {
                Land(hits, report, shot);
            }
            else if (now - report.At < MostWaited && waiting.Count < MostWaiting)
            {
                waiting.Add(report);
            }
            else
            {
                hits.AddNote(string.Create(CultureInfo.InvariantCulture, $"{report.Shooter} bullet {report.Projectile}: no shot fired it"));
            }
        }

        _reports = waiting;
    }

    // The hits of one projectile, in the order it went through them.
    private static void Land(BulletHits hits, Report report, FiredShot shot)
    {
        for (int order = 0; order < report.Hits.Count && shot.Behind(order) is { } dealt; order++)
        {
            hits.Add(report.Hits[order] with { Shot = dealt });
        }
    }

    private static BulletHit Resolve(RaidWorld raid, long shooter, BulletHitReport report, HitResult hit, IReadOnlySet<ulong> known, double now)
    {
        NetObjectReference actor = hit.HitObject.Actor;
        ulong guid = actor.ByPath ? 0 : actor.Guid;
        (WorldArc? arc, long victim) = raid.HitBody(shooter, guid);
        BulletHitTarget target = arc is not null ? BulletHitTarget.Arc
            : victim != 0 ? BulletHitTarget.Player
            : guid == 0 || NetGuid.IsStatic(guid) || known.Contains(guid) ? BulletHitTarget.World
            : BulletHitTarget.Unresolved;
        Vector3D? location = report.Actors.FirstOrDefault(entry => entry.Actor == actor)?.Location;
        return new BulletHit(shooter, report.Function, report.Id, target, guid, arc, hit, report.RangeLeft, location, now, victim);
    }

    private void Count(BulletHit hit)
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
    }

    private void Fail(long shooter, string function, InvalidPacketException error)
    {
        Undecoded++;
        _notes.Add($"{shooter} {function}: undecoded ({error.Message})");
    }

    private static string Describe(Vector3D location) => string.Create(CultureInfo.InvariantCulture, $"({location.X:0},{location.Y:0},{location.Z:0})");

    /// <summary>What one projectile hit.</summary>
    /// <param name="Shooter">The shooting player's id.</param>
    /// <param name="Projectile">The projectile's number.</param>
    /// <param name="Hits">Its hits, in the order it went through them.</param>
    /// <param name="At">Raid clock at which the report arrived, in seconds.</param>
    private sealed record Report(long Shooter, int Projectile, IReadOnlyList<BulletHit> Hits, double At)
    {
        /// <summary>The newest input frame that had arrived with its packet; null until the packet is accepted.</summary>
        public uint? Received { get; init; }
    }
}
