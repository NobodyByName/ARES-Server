using Ares.Common.Game;
using Ares.Common.Game.Skills;
using Ares.Common.Testing;
using Ares.Raid.Transport;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.Skills;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>A raider's stamina as their own client and the other clients are shown it.</summary>
public sealed class PlayerStaminaTests
{
    private const double Tick = PawnBlackboard.TickSeconds;
    private const sbyte Ahead = 126;

    // Runs out within a second and a half of sprinting.
    private static readonly StaminaProfile s_short = StaminaProfile.Default with { Maximum = 7, ExhaustedExitThreshold = 5 };

    private ScriptedPlayer _session = new(loadout: InventoryTests.StandardLoadout());
    private Dictionary<int, PendulumSlot> _frame = [];
    private uint _input = 30;
    private double _at = 100;
    private Vector3D? _position;

    private CharacterState Character => _session.Channels.SimulatedCharacter!.Value;

    [Fact]
    public void A_character_spawns_with_its_maximum_in_its_attribute_set()
    {
        Assert.DoesNotContain($"{PropertyNames.MaxStamina}.{PropertyNames.CurrentValue}", Spawned(StaminaProfile.Default).Keys);
        Dictionary<string, object?> trained = Spawned(StaminaProfile.Default with { Maximum = 125 });
        Assert.Equal(125f, trained[$"{PropertyNames.MaxStamina}.{PropertyNames.CurrentValue}"]);
        Assert.Equal(125f, trained[$"{PropertyNames.Stamina}.{PropertyNames.BaseValue}"]);
        return;

        static Dictionary<string, object?> Spawned(StaminaProfile profile)
        {
            ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout()) { Member = { Stamina = profile } };
            session.Possess();
            return InventoryTests.CharacterAttributes(session);
        }
    }

    [Fact]
    public void A_sprint_shows_each_drain_and_the_rest_after_it_each_recharge()
    {
        Ready(StaminaProfile.Default);
        Move(20, MovementButtons.Sprint);
        // The sprint's first step of the drain, then the ones after 7, 13 and 19 ticks; the last input is simulated with the next.
        Assert.Equal([98.8f, 97.6f, 96.4f], [.. Shown().Select(shown => shown.Stamina).Distinct().Select(value => MathF.Round(value, 1))]);
        Assert.Equal(0f, Shown()[^1].RechargeRate);
        Assert.All(Updates(PropertyNames.Stamina), bunch => Assert.Null(bunch.Sequence));

        _session.Sent.Clear();
        Move(20, MovementButtons.None, forward: 0);
        Assert.Equal(9f, Shown()[^1].RechargeRate);
        // The character still sprints, and pays for it, until it has braked to a stop.
        Assert.Equal([95.2f, 94f, 92.8f, 94.6f], [.. Shown().Select(shown => shown.Stamina).Distinct().Select(value => MathF.Round(value, 1))]);

        // A full character at rest sends nothing more.
        Move(60, MovementButtons.None, forward: 0);
        Assert.Equal(100f, Shown()[^1].Stamina);
        _session.Sent.Clear();
        Move(20, MovementButtons.None, forward: 0);
        Assert.Empty(Shown());
    }

    [Fact]
    public void A_lost_last_update_goes_again()
    {
        // Nothing recharges, so the stamina stays where the sprint's first drain leaves it.
        Ready(StaminaProfile.Default with { RechargeMultiplier = 0 });
        while (Shown().Count == 0)
        {
            _session.LoseNextPacket = true;
            Move(1, MovementButtons.Sprint);
        }

        StaminaAttributes lost = Assert.Single(Shown());
        _session.Sent.Clear();
        Move(4, MovementButtons.None, forward: 0);
        Assert.Equal([lost], Shown());
    }

    [Fact]
    public void A_last_update_whose_loss_shows_late_goes_again()
    {
        Ready(StaminaProfile.Default with { RechargeMultiplier = 0 });
        _session.HoldAcknowledgements = true;
        Move(10, MovementButtons.Sprint);
        Move(20, MovementButtons.None, forward: 0);
        StaminaAttributes last = Shown()[^1];
        _session.Sent.Clear();
        // While the client has not answered, the update may still arrive.
        Move(10, MovementButtons.None, forward: 0);
        Assert.Empty(Shown());

        _session.HoldAcknowledgements = false;
        _session.AcknowledgeSent(received: false);
        Move(4, MovementButtons.None, forward: 0);
        Assert.Equal([last], Shown());
    }

    [Fact]
    public void A_lost_last_update_goes_again_when_the_sender_has_forgotten_its_loss()
    {
        Ready(StaminaProfile.Default with { RechargeMultiplier = 0 });
        while (Shown().Count == 0)
        {
            _session.LoseNextPacket = true;
            Move(1, MovementButtons.Sprint);
        }

        StaminaAttributes lost = Assert.Single(Shown());
        for (int other = 0; other < 300; other++)
        {
            _session.Io.Sender.QueueUnreliable(new ChannelBunch(ChannelLayout.Pawn, [], 0), UnreliableContent.Stamina);
        }

        _session.Flush("other updates");
        _session.Sent.Clear();
        Move(4, MovementButtons.None, forward: 0);
        Assert.Equal([lost], Shown());
    }

    [Fact]
    public void A_new_maximum_goes_reliably_with_the_stamina()
    {
        Ready(StaminaProfile.Default);
        _session.Member.Stamina = StaminaProfile.Default with { Maximum = 60 };
        Move(3, MovementButtons.None, forward: 0);
        ChannelBunch bunch = Assert.Single(Updates(PropertyNames.MaxStamina));
        Assert.NotNull(bunch.Sequence);
        Dictionary<string, object?> update = Assert.Single(InventoryTests.AttributeUpdates([bunch], _session.Player));
        Assert.Equal((60f, 60f), (update[Current(PropertyNames.MaxStamina)], update[Current(PropertyNames.Stamina)]));
    }

    [Fact]
    public void Running_out_and_recovering_each_send_a_frame_that_marks_the_character()
    {
        Ready(s_short);
        Assert.False(Exhausted(_frame));
        int frames = _session.Channels.BlackboardFrames;
        List<bool> marks = [];
        for (int tick = 0; tick < 90; tick++)
        {
            int before = _session.Channels.BlackboardFrames;
            Move(1, MovementButtons.Sprint);
            if (_session.Channels.BlackboardFrames > before)
            {
                marks.Add(Exhausted(_frame));
            }
        }

        Assert.Equal([true, false], marks[..2]);
        Assert.Equal(frames + marks.Count, _session.Channels.BlackboardFrames);
    }

    [Fact]
    public void A_character_a_roll_exhausts_is_marked_once_the_roll_is_over()
    {
        Ready(StaminaProfile.Default with { Maximum = 20 });
        int frames = _session.Channels.BlackboardFrames;
        Move(1, MovementButtons.DodgeRoll);
        int held = 0;
        while (_session.Channels.BlackboardFrames == frames)
        {
            Move(1, MovementButtons.None, forward: 0);
            Assert.True(++held < 60);
        }

        Assert.True(held > 10);
        Assert.True(Exhausted(_frame));
    }

    [Fact]
    public void An_exhausted_change_on_a_ladder_waits_until_the_character_is_off_it()
    {
        Ready(s_short with { RechargeMultiplier = 0 });
        Ladder ladder = _session.Raid.Ladders.Ladders.Where(candidate => candidate.Cell == _session.Door.Cell).MaxBy(candidate => candidate.Height)!;
        _position = LadderLine.From(TestGameData.Dam.Ladders[ladder.Index]).Origin;
        Move(5, MovementButtons.None, forward: 0);
        int entry = LadderLogic.InteractionComponents.ToList().FindIndex(component => component != LadderParameters.TopEntryInteraction);
        _session.Input(_input, _input + 1, press: ladder.Interactions[entry], position: _position);
        _input++;
        _session.Service(_at += Tick);
        Move(2, MovementButtons.None, forward: 0);
        Assert.True(Character.OnLadder);

        int frames = _session.Channels.BlackboardFrames;
        while (!Character.Exhausted)
        {
            Climb(MovementButtons.Sprint, Ahead);
            Assert.True(_at < 120);
        }

        Climb(MovementButtons.None, 0);
        Climb(MovementButtons.None, 0);
        Assert.True(Character.OnLadder);
        Assert.Equal(frames, _session.Channels.BlackboardFrames);
        while (Character.OnLadder)
        {
            Climb(MovementButtons.Sprint, -Ahead);
            Assert.True(_at < 120);
        }

        Move(10, MovementButtons.None, forward: 0);
        Assert.True(_session.Channels.BlackboardFrames > frames);
        Assert.True(Exhausted(_frame));
        return;

        // The client reports itself where the server has it.
        void Climb(MovementButtons buttons, sbyte forward)
        {
            _position = Character.Position;
            Move(1, buttons, forward: forward);
        }
    }

    [Fact]
    public void A_player_who_connects_again_goes_on_with_the_stamina_left()
    {
        Ready(StaminaProfile.Default with { RechargeMultiplier = 0 });
        Move(30, MovementButtons.Sprint);
        float left = _session.Member.StaminaLeft!.Value.Stamina;
        Assert.InRange(left, 90, 96);

        ScriptedPlayer again = new(_session, _session.Principal.UserId, reserved: true);
        again.Possess();
        Assert.Same(_session.Member, again.Member);
        Assert.Equal(left, InventoryTests.CharacterAttributes(again)[$"{PropertyNames.Stamina}.{PropertyNames.BaseValue}"]);
        again.Settle(30, _at + 1);
        Assert.InRange(again.Member.StaminaLeft!.Value.Stamina, left - 0.01f, left + 0.01f);
    }

    [Fact]
    public void A_raised_maximum_holds_from_the_first_simulated_tick()
    {
        Ready(StaminaProfile.Default with { Maximum = 125 });
        Assert.Equal((125f, 125f), (_session.Member.StaminaLeft!.Value.Stamina, _session.Member.StaminaLeft!.Value.Maximum));
        Assert.Empty(Updates(PropertyNames.MaxStamina));
    }

    [Fact]
    public void A_teleport_keeps_an_exhausted_character_exhausted()
    {
        Ready(s_short);
        while (!Exhausted(_frame))
        {
            Move(1, MovementButtons.Sprint);
        }

        Vector3D there = _session.Member.Spawn.Location with { X = _session.Member.Spawn.Location.X + 300 };
        Assert.Equal(AdminRefusal.None, _session.Channels.Teleport(there));
        int frames = _session.Channels.BlackboardFrames;
        Move(1, MovementButtons.None, forward: 0);
        Assert.Equal(frames + 1, _session.Channels.BlackboardFrames);
        Assert.True(Exhausted(_frame));
    }

    [Fact]
    public void A_load_over_the_limit_slows_the_recharge_of_the_stamina()
    {
        Assert.Equal(1.8f, Recharged(0), 0.01f);
        float loaded = Recharged(15);
        Assert.InRange(loaded, 0.1f, 1.7f);
        // The least slowdown leaves the penalty whole; none takes it off.
        Assert.Equal(loaded, Recharged(15, slowdown: 1), 0.01f);
        Assert.Equal(1.8f, Recharged(15, slowdown: 0), 0.01f);
    }

    [Fact]
    public void The_carry_weight_skill_lets_a_raider_carry_more_before_the_recharge_slows()
    {
        SkillRank skill = PlayerSkillTests.Highest(PlayerSkillTests.CarryWeight);
        double extra = PlayerSkillTests.CarryWeight.LevelValues[^1];
        Assert.InRange(Recharged(extra / 2), 0.1f, 1.79f);
        Assert.Equal(1.8f, Recharged(extra / 2, skills: skill), 0.001f);
        // Above the raised limit too, only the weight over it counts.
        Assert.InRange(Recharged(extra * 2, skills: skill), Recharged(extra * 2) + 0.01f, 1.79f);
    }

    [Fact]
    public void The_recharge_buffer_skill_slows_the_recharge_less_above_the_limit()
    {
        SkillRank skill = PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.StaminaRegenWeightBuffer));
        Assert.InRange(Recharged(15, skills: skill), Recharged(15) + 0.01f, 1.79f);
        Assert.Equal(1.8f, Recharged(0, skills: skill), 0.01f);
    }

    [Theory]
    [InlineData(GameNames.SkillTags.TraversalStaminaCost, MovementButtons.Sprint, 1)]
    [InlineData(GameNames.SkillTags.DodgeRollStaminaCost, MovementButtons.DodgeRoll, 1)]
    [InlineData(GameNames.SkillTags.DodgeRollStaminaCost, MovementButtons.Sprint, 0)]
    [InlineData(GameNames.SkillTags.TraversalStaminaCost, MovementButtons.DodgeRoll, 0)]
    public void The_cost_skills_save_stamina_on_their_own_movement_only(string skill, MovementButtons buttons, double share)
    {
        CharacterSkillDefinition definition = PlayerSkillTests.Skill(skill);
        float unskilled = Spent();
        Assert.True(unskilled > 0);
        Assert.Equal(unskilled * (1 - (share * (1 - definition.LevelValues[^1]))), Spent(PlayerSkillTests.Highest(definition)), 0.01);
        return;

        float Spent(params SkillRank[] skills)
        {
            PlayerStaminaTests test = new() { _session = new ScriptedPlayer(loadout: InventoryTests.StandardLoadout() with { Skills = skills }) };
            test.Ready(test._session.Member.Stamina);
            test.Move(2, buttons);
            return StaminaProfile.Default.Maximum - test.Character.Stamina.Stamina;
        }
    }

    [Fact]
    public void Other_players_get_the_stamina_twice_a_second_and_the_exhausted_mark()
    {
        ScriptedPlayer watcher = new(_session, 43);
        watcher.Possess();
        Ready(s_short with { Maximum = 100 });
        (_, _at) = watcher.Settle(30, _at);
        (int channel, Dictionary<int, PendulumSlot> seen) = MultiplayerTests.Watch(watcher, _session, ref _input, ref _at, _session.Member.Spawn.Location);
        Assert.False(Exhausted(seen));
        watcher.Sent.Clear();
        Move(60, MovementButtons.Sprint, watcher);
        List<StaminaAttributes> shown = Shown(watcher, channel);
        Assert.InRange(shown.Count, 3, 5);
        Assert.True(shown[^1].Stamina < shown[0].Stamina);
        Assert.Equal(100f, shown[^1].MaxStamina);

        _session.Member.Stamina = s_short;
        for (int tick = 0; tick < 60 && _session.Channels.BlackboardFrames > 0 && !Exhausted(seen); tick++)
        {
            Move(1, MovementButtons.Sprint);
            seen = MultiplayerTests.WatchedFrame(watcher, channel, _at, seen) ?? seen;
        }

        Assert.True(Exhausted(seen));
    }

    // One step of the recharge at rest of a raider who carries this much, up to half as much more, over the limit without skills.
    private static float Recharged(double excess, int slowdown = RaidSettings.DefaultOverweightSlowdownPercent, params SkillRank[] skills)
    {
        RaidGameData data = new(TestGameData.Data, TestGameData.Dam, ShippedContent.Value, RaidSettings.Default with { OverweightSlowdownPercent = slowdown });
        PlayerStaminaTests test = new() { _session = new ScriptedPlayer(loadout: InventoryTests.StandardLoadout() with { Skills = skills }, gameData: data) };
        test.Ready(test._session.Member.Stamina);
        RaidInventory inventory = test._session.Member.Inventory;
        while (excess > 0 && inventory.Weight < inventory.MaxWeight + excess)
        {
            double most = inventory.MaxWeight + (excess * 1.5) - inventory.Weight;
            ushort item = inventory.Items.UnitWeights.Where(entry => entry.Value <= most).MaxBy(entry => entry.Value).Key;
            Assert.Equal(1, inventory.PickUp(new ContainerItem(item, Guid.NewGuid(), 1, 1)));
        }

        test.Move(30, MovementButtons.Sprint);
        test.Move(3, MovementButtons.None, forward: 0);
        test._session.Sent.Clear();
        test.Move(20, MovementButtons.None, forward: 0);
        float[] steps = [.. test.Shown().Select(shown => shown.Stamina).Distinct()];
        return steps[^1] - steps[^2];
    }

    // Possesses the character with this profile and lets it settle, following its frames.
    private void Ready(StaminaProfile profile)
    {
        _session.Member.Stamina = profile;
        _session.Possess();
        _frame = _session.SpawnState;
        while (_session.Channels.BlackboardFrames < ScriptedPlayer.SettledFrames)
        {
            Move(3, MovementButtons.None, forward: 0);
        }

        Move(10, MovementButtons.None, forward: 0);
        _session.Sent.Clear();
    }

    // Input frames with these buttons held, each serviced on its own.
    private void Move(int ticks, MovementButtons buttons, ScriptedPlayer? watcher = null, sbyte forward = Ahead)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            _session.Input(_input, _input + 1, position: _position ?? _session.Member.Spawn.Location, forward: forward, buttons: buttons);
            _input++;
            int frames = _session.Channels.BlackboardFrames;
            int sent = _session.Sent.Count;
            _session.Service(_at += Tick);
            if (_session.Channels.BlackboardFrames > frames && _frame.Count > 0)
            {
                List<ChannelBunch> earlier = _session.Sent[..sent];
                _session.Sent.RemoveRange(0, sent);
                _frame = _session.PawnFrame(_frame);
                _session.Sent.InsertRange(0, earlier);
            }

            watcher?.Service(_at);
        }
    }

    // The stamina updates of the character the client was sent since the last clear.
    private List<StaminaAttributes> Shown() => Shown(_session, ChannelLayout.Pawn);

    private List<StaminaAttributes> Shown(ScriptedPlayer client, int channel) =>
        [.. InventoryTests.AttributeUpdates(client.Sent.Where(bunch => bunch.Channel == channel), _session.Player).Where(update => update.ContainsKey(Current(PropertyNames.Stamina)))
            .Select(update => new StaminaAttributes((float)update[Current(PropertyNames.Stamina)]!,
                (float)(update.GetValueOrDefault(Current(PropertyNames.MaxStamina)) ?? _session.Member.Stamina.Maximum), (float)update[Current(PropertyNames.StaminaRechargeRate)]!))];

    // The bunches the client was sent that update an attribute of its character.
    private List<ChannelBunch> Updates(string attribute) => [.. _session.Sent.Where(bunch => bunch.Channel == ChannelLayout.Pawn
        && InventoryTests.AttributeUpdates([bunch], _session.Player).Exists(update => update.ContainsKey(Current(attribute))))];

    private static string Current(string attribute) => $"{attribute}.{PropertyNames.CurrentValue}";

    // Whether a frame marks its character exhausted, in its action flags and its graph tags alike.
    private static bool Exhausted(Dictionary<int, PendulumSlot> frame)
    {
        bool flag = (Value(frame[PawnBlackboard.ActionStateSlot], PawnBlackboard.ActionFlagsField) & PawnBlackboard.ExhaustedActionFlag) != 0;
        bool tag = (Value(frame[PawnBlackboard.GraphStateSlot], PawnBlackboard.GraphUpperTagsField) & TestGameData.Tags.StatusExhausted.Mask) != 0;
        Assert.Equal(flag, tag);
        return flag;
    }

    private static ulong Value(PendulumSlot slot, int field) => PendulumCodec.Integer(PendulumRegistry.Descriptors[slot.DescriptorId!.Value].Fields[field], slot.Value);
}
