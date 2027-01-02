using System.Globalization;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>
/// A ride on the lift inside the fallen Emperor, with the collision of the real map. The lift is one tall piston with a disk every
/// nine metres. It rests nowhere: wherever it turns back, a disk is at the foot of the shaft and the second one above it at the
/// balcony, so one and the same disk carries raiders from one to the other, in both directions.
/// </summary>
public sealed class EmperorLiftTests
{
    private const double Ride = 8;
    private const double Way = 1800;

    // The middle of the piston, and the tops of its disks at the foot and at the balcony when it turns back (cm).
    private const double MiddleX = -35995.3;
    private const double MiddleY = 1585.9;
    private const double Foot = -11337;
    private const double Balcony = Foot + Way;

    // The magnet around the foot, from which raiders pull themselves up onto the disk.
    private const double Magnet = -11636;

    // How far from the middle a raider rides, and waits on the magnet and on the balcony.
    private const double OnDisk = 185;
    private const double Beside = 480;

    // The floors of the halls the shaft opens into above the balcony, and how far from the middle a raider waits there.
    private const double LowHall = -7940;
    private const double MiddleHall = -6340;
    private const double HighHall = -5133;
    private const double InHall = 430;

    private const double DiskEvery = 898;

    private const double ClimbSeconds = 0.7;
    private const double StepSeconds = 0.9;

    /// <summary>What a raider does on the disk.</summary>
    public enum Riding
    {
        Standing,
        Walking,
        Jumping,
    }

    /// <summary>
    /// Only the clients move the piston and the raiders on it. The raid takes the raiders to be where their clients have them: it
    /// neither hurts them nor moves them, and has them on the floor again at the other end.
    /// </summary>
    [RealDataTheory]
    [InlineData(true, Riding.Standing, 0)]
    [InlineData(true, Riding.Standing, 0.25)]
    [InlineData(true, Riding.Walking, 0.1)]
    [InlineData(true, Riding.Jumping, 0.1)]
    [InlineData(false, Riding.Standing, 0)]
    [InlineData(false, Riding.Standing, 0.25)]
    [InlineData(false, Riding.Walking, 0.1)]
    [InlineData(false, Riding.Jumping, 0.1)]
    public void A_raider_rides_between_the_foot_of_the_shaft_and_the_balcony(bool up, Riding riding, double lag)
    {
        Follow(up, riding, lag, Place, up ? Balcony : Magnet);
        return;

        // Where the client has its raider at a time since the piston turned, whether the disk carries them, and what they press.
        (Vector3D Position, bool Rides, MovementButtons Buttons) Place(double since)
        {
            double disk = Disk(up, Foot, since);
            switch (since)
            {
                case < 0:
                    // Onto the disk in the last moment before it leaves.
                    double on = Math.Clamp(1 + (since / (up ? ClimbSeconds : StepSeconds)), 0, 1);
                    double from = up ? Magnet : Balcony;
                    return (At(Beside - (on * (Beside - OnDisk)), 0, from + (Math.Min(1, on * 2) * (disk - from)) + 1), false, MovementButtons.None);
                case < Ride:
                    return OnTheDisk(riding, since, riding == Riding.Walking ? since : 0, disk);
            }

            double turned = riding == Riding.Walking ? Ride : 0;
            double off = since - Ride;
            double radius = OnDisk + (Math.Clamp(off / StepSeconds, 0, 1) * (Beside - OnDisk));
            if (up)
            {
                return (At(radius, turned, Balcony + 1), false, MovementButtons.None);
            }

            // Off the edge of the disk, three metres down onto the magnet.
            double fallen = Math.Max(0, off - (StepSeconds * (275 - OnDisk) / (Beside - OnDisk)));
            return (At(radius, turned, Math.Max(Magnet, Foot - (490 * fallen * fallen)) + 1), false, MovementButtons.None);
        }
    }

    /// <summary>
    /// Above the balcony, the shaft opens into three halls. Raiders change to the disk that comes by, and step off while it passes
    /// the floor they want, or where it turns if it goes no farther.
    /// </summary>
    [RealDataTheory]
    [InlineData(true, 2, Balcony, 0, LowHall, Math.PI, Riding.Standing)]
    [InlineData(true, 2, Balcony, 0, LowHall, Math.PI, Riding.Jumping)]
    [InlineData(false, 2, LowHall, Math.PI, Balcony, 0, Riding.Standing)]
    [InlineData(true, 4, LowHall, Math.PI, MiddleHall, Math.PI, Riding.Standing)]
    [InlineData(false, 4, MiddleHall, Math.PI, LowHall, Math.PI, Riding.Standing)]
    [InlineData(true, 5, MiddleHall, Math.PI, HighHall, 1.5 * Math.PI, Riding.Standing)]
    [InlineData(false, 5, HighHall, 1.5 * Math.PI, MiddleHall, Math.PI, Riding.Standing)]
    public void A_raider_rides_on_to_the_halls_above(bool up, int disk, double from, double fromAngle, double to, double toAngle, Riding riding)
    {
        double lowest = Foot + (disk * DiskEvery);
        double boards = Passes(from);
        double leaves = Passes(to);
        Assert.True(leaves > boards + 2);
        Follow(up, riding, lag: 0.1, Place, to);
        return;

        (Vector3D Position, bool Rides, MovementButtons Buttons) Place(double since)
        {
            double height = Disk(up, lowest, since);
            if (since < boards)
            {
                double on = Math.Clamp(1 + ((since - boards) / ClimbSeconds), 0, 1);
                return (At(InHall - (on * (InHall - OnDisk)), fromAngle, from + (Math.Min(1, on * 2) * (height - from)) + 1), false, MovementButtons.None);
            }

            // Round to the side they leave on.
            double turned = fromAngle + ((toAngle - fromAngle) * Math.Clamp((since - boards) / (leaves - boards), 0, 1));
            if (since < leaves)
            {
                return OnTheDisk(riding, since - boards, turned, height);
            }

            double off = Math.Clamp((since - leaves) / StepSeconds, 0, 1);
            return (At(OnDisk + (off * (InHall - OnDisk)), toAngle, Disk(up, lowest, leaves) + (off * (to - Disk(up, lowest, leaves))) + 1), false, MovementButtons.None);
        }

        // The time since the piston turned when the disk is level with a floor, or as near as it comes.
        double Passes(double floor) => Enumerable.Range(0, (int)(Ride * 100) + 1).Select(step => step / 100.0).MinBy(since => Math.Abs(Disk(up, lowest, since) - floor));
    }

    // Plays a ride as the raider's client tells it, from before they get on until they stand on the floor at the other end.
    private static void Follow(bool up, Riding riding, double lag, Func<double, (Vector3D Position, bool Rides, MovementButtons Buttons)> place, double floor)
    {
        RaidGameData game = RealMaps.Game(GameNames.Maps.PendolaPass);
        Assert.SkipWhen(game.LacksEmperorInterior, "the game data is older than what works inside the Emperor");
        ScriptedPlayer session = new(gameData: game, collision: RealMaps.Collision(GameNames.Maps.PendolaPass)) { Member = { Vanished = true } };
        EmperorInteriorStates states = session.Raid.Emperor!;
        int lift = states.Design.Platforms.Index().First(platform => platform.Item.Actor.StartsWith("BP_MovablePlatform_Collector_Elevator", StringComparison.Ordinal)).Index;
        session.Possess();
        (uint frame, double at) = session.Settle(30, 100);
        SwitchOffTheField(session, states, ref at);

        // The next time the piston turns where this raider gets on.
        double boards = Ride * (((int)(session.Raid.WorldSeconds(at) / Ride / 2) * 2) + (up ? 3 : 4));
        Assert.Equal(AdminRefusal.None, session.Channels.Teleport(Place(session.Raid.WorldSeconds(at) - lag).Position, 0));
        while (session.Raid.WorldSeconds(at) - lag < boards - 2)
        {
            Report();
        }

        Assert.False(session.Channels.TeleportPending);
        int reseeds = session.Channels.PositionJumps;
        double worst = 0;
        while (session.Raid.WorldSeconds(at) - lag < boards + Ride + 4)
        {
            Report();
            CharacterState character = session.Channels.SimulatedCharacter!.Value;
            worst = Math.Max(worst, Math.Abs(character.Position.Z - Place(session.Raid.WorldSeconds(at) - lag).Position.Z));
        }

        Assert.Equal(up ? MovablePlatformState.MovingToEnd : MovablePlatformState.MovingToStart, states.View(lift).Platform.State);
        Assert.Empty(session.Raid.PlayerDamage.Events);
        Assert.Equal(100, session.Member.Vitals.Health);
        Assert.Equal((reseeds, null), (session.Channels.PositionJumps, session.Channels.MovesOverLimit));
        CharacterState end = session.Channels.SimulatedCharacter!.Value;
        Assert.False(end.Body?.Airborne);
        Assert.Equal(floor, end.Position.Z, 15.0);
        Assert.True(worst < 60, string.Create(CultureInfo.InvariantCulture, $"{worst:F1} cm from where the client has the raider"));
        return;

        void Report()
        {
            (Vector3D position, bool rides, MovementButtons buttons) = Place(session.Raid.WorldSeconds(at) - lag);
            if (rides)
            {
                session.MovingGround[frame + 1] = new ReportedGround(session.Raid.WorldSeconds(at) - lag, 0, 0);
            }

            session.Input(frame, frame + 1, position: position, buttons: buttons, forward: riding == Riding.Walking && rides ? (sbyte)127 : (sbyte)0);
            session.Service(at);
            (frame, at) = (frame + 1, at + PawnBlackboard.TickSeconds);
        }

        (Vector3D Position, bool Rides, MovementButtons Buttons) Place(double world) => place(world - boards);
    }

    // Where the top of a disk is at a time since the piston turned.
    private static double Disk(bool up, double lowest, double since)
    {
        double ride = Math.Clamp(since / Ride, 0, 1);
        double share = ride * ride * (3 - (2 * ride));
        return lowest + ((up ? share : 1 - share) * Way);
    }

    private static (Vector3D Position, bool Rides, MovementButtons Buttons) OnTheDisk(Riding riding, double since, double angle, double disk)
    {
        double jump = riding == Riding.Jumping ? since % 2 : 0;
        double height = Math.Max(0, (420 * jump) - (490 * jump * jump));
        return (At(OnDisk, angle, disk + height + 1), height <= 0, riding == Riding.Jumping && jump < PawnBlackboard.TickSeconds ? MovementButtons.Jump : MovementButtons.None);
    }

    private static Vector3D At(double radius, double angle, double height) => new(MiddleX + (radius * Math.Cos(angle)), MiddleY + (radius * Math.Sin(angle)), height);

    // The gate opens, the weak points go, and the magnet comes to rest.
    private static void SwitchOffTheField(ScriptedPlayer session, EmperorInteriorStates states, ref double at)
    {
        RaidWorld raid = session.Raid;
        Assert.True(raid.DoorStates.Unlock(raid.GameData.Map.Doors.Index().First(door => door.Item.Actor == states.Design.Gate).Index));
        session.Service(at += 0.1);
        foreach (EmperorRelay relay in states.Design.Relays)
        {
            foreach ((int point, EmperorWeakPoint placed) in states.Design.WeakPoints.Index())
            {
                if (relay.Counts.Contains(placed.Actor))
                {
                    states.Hurt(point, 1000, raid.WorldSeconds(at));
                }
            }

            session.Service(at += 0.1);
            session.Service(at += relay.DelaySeconds + 1);
        }

        Assert.False(states.FieldOn);
    }
}
