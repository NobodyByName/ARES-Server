using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.Tests.World;

/// <summary>What operators read of a character that got somewhere without moving there.</summary>
public sealed class PositionJumpTests
{
    [Fact]
    public void A_jump_is_counted_and_described_once()
    {
        (ScriptedPlayer session, uint frame, double at, Vector3D spawn) = Standing();
        Assert.Equal((0, null), (session.Channels.PositionJumps, session.Channels.MovesOverLimit));
        Assert.Empty(session.Channels.TakeDescribedPositionJumps());

        Vector3D away = spawn with { X = spawn.X + 1000 };
        Stand(session, ref frame, ref at, away, 1);

        Assert.Equal(1, session.Channels.PositionJumps);
        Assert.StartsWith("1 on foot", session.Channels.MovesOverLimit, StringComparison.Ordinal);
        string described = Assert.Single(session.Channels.TakeDescribedPositionJumps());
        Assert.StartsWith($"player {session.Member.Id}, frame {frame}: 1000 cm along, 0 up from ", described, StringComparison.Ordinal);
        Assert.Contains("; no fight; ", described, StringComparison.Ordinal);
        Assert.EndsWith(" m away", described, StringComparison.Ordinal);
        Assert.Empty(session.Channels.TakeDescribedPositionJumps());
        // The raid takes the client's word for it.
        Assert.Equal(away.X, session.Channels.CharacterPosition!.Value.X, 1.0);
    }

    [Fact]
    public void A_player_gets_a_few_lines_in_a_raid_however_often_they_connect()
    {
        (ScriptedPlayer session, uint frame, double at, Vector3D spawn) = Standing();
        JumpAbout(session, ref frame, ref at, spawn, 3);
        Assert.Equal((3, 3), (session.Channels.PositionJumps, session.Channels.TakeDescribedPositionJumps().Count));
        session.Service(at += 20);

        ScriptedPlayer again = new(session, session.Principal.UserId, reserved: true);
        again.Possess();
        (frame, at) = again.Settle(30, at);
        Stand(again, ref frame, ref at, spawn, 70);
        Assert.Equal(3, again.Channels.PositionJumps);
        JumpAbout(again, ref frame, ref at, spawn, 6);

        Assert.Equal((9, 2), (again.Channels.PositionJumps, again.Channels.TakeDescribedPositionJumps().Count));
    }

    [Fact]
    public void A_teleport_by_the_raid_is_no_jump()
    {
        (ScriptedPlayer session, uint frame, double at, Vector3D spawn) = Standing();
        Vector3D destination = spawn with { X = spawn.X + 5000 };

        Assert.Equal(AdminRefusal.None, session.Channels.Teleport(destination));
        Stand(session, ref frame, ref at, spawn, 5);
        Assert.True(session.Channels.TeleportPending);
        Stand(session, ref frame, ref at, destination, 70);

        Assert.False(session.Channels.TeleportPending);
        Assert.Equal((0, null), (session.Channels.PositionJumps, session.Channels.MovesOverLimit));
    }

    // A player who has stood at their spawn for some seconds.
    private static (ScriptedPlayer Session, uint Frame, double At, Vector3D Spawn) Standing()
    {
        Vector3D spawn = new ScriptedPlayer().Member.Spawn.Location;
        ScriptedPlayer session = new(collision: ArcWreckLootTests.Floor(spawn));
        session.Possess();
        (uint frame, double at) = session.Settle(30, 101);
        Stand(session, ref frame, ref at, spawn, 70);
        return (session, frame, at, spawn);
    }

    // Ten metres away and back, a jump every frame.
    private static void JumpAbout(ScriptedPlayer session, ref uint frame, ref double at, Vector3D spawn, int jumps)
    {
        for (int jump = 0; jump < jumps; jump++)
        {
            Stand(session, ref frame, ref at, jump % 2 == 0 ? spawn with { X = spawn.X + 1000 } : spawn, 1);
        }
    }

    private static void Stand(ScriptedPlayer session, ref uint frame, ref double at, Vector3D position, int frames)
    {
        for (int sent = 0; sent < frames; sent++)
        {
            session.Input(frame, frame + 1, position: position);
            session.Service(at += 1.0 / 30);
            frame++;
        }
    }
}
