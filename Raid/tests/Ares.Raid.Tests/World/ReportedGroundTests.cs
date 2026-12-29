using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.Tests.World;

/// <summary>What operators read of characters whose client says that they stand on an object that can move.</summary>
public sealed class ReportedGroundTests
{
    [Fact]
    public void Getting_on_and_off_is_told_once_each_however_long_it_lasts()
    {
        ScriptedPlayer session = new();
        session.Possess();
        (uint frame, double at) = session.Settle(30, 101);
        Vector3D place = session.Member.Spawn.Location;
        Stand(5, _ => null);
        Assert.Empty(session.Channels.TakeDescribedGround());
        Assert.False(Assert.Single(session.Raid.SensedPlayers()).OnMovingObject);

        // The pose's time goes on with every frame.
        Stand(30, _ => new ReportedGround(at - 100.1, 90, 0), rise: 10);
        string on = Assert.Single(session.Channels.TakeDescribedGround());
        Assert.StartsWith($"player {session.Member.Id}, frame ", on, StringComparison.Ordinal);
        Assert.Contains(": stands on an object it does not name, its pose at ", on, StringComparison.Ordinal);
        Assert.EndsWith(" s ago), yaw 90.0", on, StringComparison.Ordinal);
        Assert.True(Assert.Single(session.Raid.SensedPlayers()).OnMovingObject);

        Stand(5, _ => new ReportedGround(at - 100.1, 90, 0x1a2));
        Assert.Contains("stands on object 0x1a2, its pose at ", Assert.Single(session.Channels.TakeDescribedGround()), StringComparison.Ordinal);

        Stand(5, _ => null);
        Assert.Contains(": stands on the level or on nothing; 0.2 s on the one before, 0 cm up", Assert.Single(session.Channels.TakeDescribedGround()), StringComparison.Ordinal);
        return;

        void Stand(int frames, Func<uint, ReportedGround?> ground, double rise = 0)
        {
            for (int sent = 0; sent < frames; sent++)
            {
                if (ground(frame + 1) is { } moving)
                {
                    session.MovingGround[frame + 1] = moving;
                }

                place = place with { Z = place.Z + rise };
                session.Input(frame, frame + 1, position: place);
                session.Service(at += 1.0 / 30);
                frame++;
            }
        }
    }
}
