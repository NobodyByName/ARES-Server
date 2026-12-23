using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.Tests.World;

/// <summary>A client whose input frames jump ahead: after a stall or a lost connection, or on purpose.</summary>
public sealed class InputJumpTests
{
    private const uint Far = PawnBlackboardFrames.LastTick - 100;

    [Fact]
    public void A_player_who_comes_back_far_ahead_plays_on_from_there()
    {
        ScriptedPlayer session = new(loadout: WeaponTests.WithWeapons());
        session.Possess();
        (uint frame, double at) = session.Settle(30, 100);
        Vector3D place = session.Member.Spawn.Location;
        int missing = session.Channels.MissingInputFrames;

        session.Input(frame, Far, position: place);

        // Every frame but the packet's own three and those the client reported before counts as missing.
        Assert.InRange(session.Channels.MissingInputFrames - missing, checked((int)(Far - frame) - 6), checked((int)(Far - frame)));
        Assert.Equal(0, session.Channels.InputDecodeFailures);
        Assert.Equal(Far - 1, session.Member.Motion!.Tick);
        (missing, at) = (session.Channels.MissingInputFrames, at + 60);
        for (uint next = Far; next < Far + 30; next += 3)
        {
            session.Input(next, next + 3, position: place);
            session.Service(at += 0.1);
        }

        Assert.Equal(missing, session.Channels.MissingInputFrames);
        Assert.Equal(Far + 29, session.Member.Motion!.Tick);
    }

    [Fact]
    public void Input_past_the_last_tick_of_a_raid_is_ignored()
    {
        ScriptedPlayer session = new();
        session.Possess();
        (uint frame, _) = session.Settle(30, 100);

        session.Input(frame, PawnBlackboardFrames.LastTick + 1);

        Assert.Equal((1, frame), (session.Channels.InputDecodeFailures, session.Channels.InputFrame));
        session.Input(frame, frame + 3);
        Assert.Equal(frame + 3, session.Channels.InputFrame);
    }

    [Fact]
    public void Frames_left_out_change_nothing_but_the_frame()
    {
        PlayerMovement movement = new(TestGameData.Data, TestGameData.Dam, 30, new Vector3D(10, 20, 30), 1);
        CharacterState before = movement.Advance(new InputHistory(), armed: true);

        movement.SkipTo(5000);

        Assert.Equal((5000u, before), (movement.Frame, movement.Latest));
        Assert.Equal(4970, movement.MissingFrames);
        movement.SkipTo(4000);
        Assert.Equal(5000u, movement.Frame);
        movement.Advance(new InputHistory(), armed: true);
        Assert.Equal(5001u, movement.Frame);
    }

    [Fact]
    public void What_a_hit_did_on_a_frame_left_out_happens_on_the_next_one()
    {
        CharacterState running = new(0, new Vector3D(10, 20, 30), false) { FlowMeter = 1, Stamina = StaminaState.Full(StaminaProfile.Default) with { Stamina = 20 } };
        CharacterState plain = After(_ => { });
        CharacterState hit = After(movement =>
        {
            movement.TakeHit(31);
            movement.GiveStamina(31, 15);
        });

        Assert.True(plain.FlowMeter > 0.9);
        Assert.Equal((0, plain.Stamina.Stamina + 15), (hit.FlowMeter, hit.Stamina.Stamina));
        return;

        CharacterState After(Action<PlayerMovement> change)
        {
            PlayerMovement movement = PlayerMovement.From(TestGameData.Data, TestGameData.Dam, 30, running, 1);
            change(movement);
            movement.SkipTo(5000);
            return movement.Advance(new InputHistory(), armed: true);
        }
    }
}
