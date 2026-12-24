using Ares.Raid.World.Enemies;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>What a client is told of a Firefly's flame, and what the flame does to its player.</summary>
public sealed class FireflyDeliveryTests
{
    [Fact]
    public void A_client_sees_each_flame_come_on_and_go_out_and_its_player_burns()
    {
        ScriptedPlayer session = new();
        session.Possess();
        Vector3D at = session.Member.Spawn.Location;
        (uint frame, double time) = session.Settle(30, 100, at);
        Stand(16, () => false);
        WorldArc arc = session.Raid.Arcs.Spawn(Arcs.Firefly, at with { X = at.X + 500, Z = at.Z + 300 }, default)!;
        Assert.Equal(AdminRefusal.None, session.Operator.ForceArcAlertness(arc.Index, ArcAiState.Idle, null));
        Stand(3, () => false);
        Assert.True(session.Channels.HasArc(arc.Index));
        ulong ability = session.Raid.Arcs.Roots(arc)[^1];
        Assert.Single(session.Sent, bunch => bunch.PackageExports && Exports(bunch).Contains(ability));

        session.Sent.Clear();
        Assert.True(session.Raid.Arcs.ForceFire(arc, session.Player.AiTarget));
        Stand(15, () => session.Raid.Arcs.ShotEvents.Count > 0);

        // On and off by turns, each change based on the one before; the first names no earlier key.
        SourcedGameplayCue cue = session.Raid.Arcs.FlameCue(Arcs.Firefly)!;
        Assert.Equal(new NetObjectReference(ability), cue.SourceObject);
        ActorContentBlock[] shown = [.. Shown(session, arc)];
        Assert.True(shown.Length >= 4 && shown.Length % 2 == 0, $"{shown.Length} changes");
        ActiveEffectKeys keys = ActiveEffectKeys.Initial;
        for (int index = 0; index < shown.Length; index++)
        {
            bool on = index % 2 == 0;
            ActiveEffectKeys next = on ? keys.Next with { LastId = keys.LastId + 1 } : keys.Next;
            ActorContentBlock expected = on
                ? ActiveGameplayCues.Added(cue, next.Key, keys.BaseKey, next.LastId)
                : ActiveGameplayCues.Removed(next.Key, keys.BaseKey, keys.LastId);
            Assert.Equal((expected.PayloadBits, Convert.ToHexString(expected.Payload)), (shown[index].PayloadBits, Convert.ToHexString(shown[index].Payload)));
            keys = next;
        }

        Assert.True(session.Raid.Arcs.ShotEvents[0].Pattern.ReachedTarget > 0, "no flame reached the player");
        Assert.Equal($"firefly {arc.Index} flame", Assert.Single(session.Member.Burning.Burns).Source.Name);
        return;

        void Stand(double seconds, Func<bool> done)
        {
            for (double end = time + seconds; time < end && !done(); time += 0.1)
            {
                session.Input(frame, frame + 1, position: at);
                session.Service(time);
                frame++;
            }
        }
    }

    // The changes sent of the ARC's ability system.
    private static IEnumerable<ActorContentBlock> Shown(ScriptedPlayer session, WorldArc arc) =>
        session.Sent.Where(bunch => bunch is { Opened: false, CloseReason: null, PackageExports: false, Sequence: not null } && OfComponent(bunch))
            .Select(bunch => StableSubobjectContent.Read(new BitReader(bunch.Payload, bunch.PayloadBits)))
            .Where(content => content.Guid == arc.AbilitySystem)
            .Select(content => content.Content);

    // Whether a bunch starts with content of one of the actor's components.
    private static bool OfComponent(ChannelBunch bunch)
    {
        BitReader reader = new(bunch.Payload, bunch.PayloadBits);
        return reader.Remaining >= 2 && !reader.ReadBit() && !reader.ReadBit();
    }

    private static IReadOnlyList<ulong> Exports(ChannelBunch bunch) => [.. ObjectExports.Read(new BitReader(bunch.Payload, bunch.PayloadBits)).Exports.Records.Keys];
}
