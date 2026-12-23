using System.Numerics;
using Ares.Common.Game.Loot;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>Players searching destroyed ARCs.</summary>
public sealed class ArcWreckLootTests
{
    private const double Tick = 0.1;
    private const int MenuClosed = PendulumInput.LootingMenuClosedRequest | PendulumInput.LastInteractionSuccessfulFlag;

    private static ArcLootSettings Settings => TestGameData.Raid.ArcLoot;

    [Fact]
    public void A_wreck_is_searched_its_items_revealed_one_by_one_and_taken_and_left_empty_it_goes()
    {
        Scene scene = new(Arcs.Wasp);
        (ScriptedPlayer first, ScriptedPlayer second) = (scene.First, scene.Second);
        WorldArc arc = scene.Arc;
        ArcWreckLoot loot = scene.Loot;
        int channel = scene.Channel(first);
        RaidInventory inventory = first.Member.Inventory;
        int id = ArcWreckLoot.ContainerId(arc.Index, 0);
        Assert.Equal([new ArcDebrisContainer(id, 0)], Service(scene.Arcs, arc).Containers);
        Assert.Empty(Service(scene.Arcs, arc).RemovedParts);

        // The press shows the wreck in use to both players; it opens once the character is lined up.
        scene.Clear();
        double pressed = scene.Press(first);
        Assert.All(scene.Players, player => Assert.True(player.Channels.HasArc(arc.Index)));
        Assert.Null(inventory.OpenLoot);
        Assert.Equal(CurrentInteractionState.Ongoing, loot.ViewOf(new WreckPart(arc.Index, 0)).State);
        Assert.Equal(42, loot.HolderOf(new WreckPart(arc.Index, 0)));
        ChannelBunch used = scene.Arcs.WreckSearchBunch(arc, 0, channel, [], loot.ViewOf(new WreckPart(arc.Index, 0)));
        scene.Run(Tick);
        Assert.Contains(first.Sent, bunch => Same(bunch, used));
        Assert.Contains(second.Sent, bunch => Same(bunch, scene.Arcs.WreckSearchBunch(arc, 0, scene.Channel(second), [], loot.ViewOf(new WreckPart(arc.Index, 0)))));
        scene.RunUntil(() => inventory.OpenLoot is not null, 2);
        Assert.InRange(scene.Now - pressed, Settings.OpenSeconds, Settings.OpenSeconds + (3 * Tick));

        // The wreck's items are among the player's containers under the id the ARC names, all hidden, and the loot screen opens.
        double opened = scene.Now;
        Assert.Equal((uint)id ^ 0x80000000UL, OpenContainerId(inventory));
        IReadOnlyList<ContainerItem?> items = loot.Items(new WreckPart(arc.Index, 0));
        Assert.Equal(items, inventory.LootItems);
        Assert.InRange(items.Count, 4, 5);
        Assert.All(items, item => Assert.Equal(ItemSource.PickupEnemy, item!.Source));
        Assert.Equal(0, Shown(inventory));
        Assert.Contains(first.Sent, bunch => Same(bunch, Bunches.Actor(ChannelLayout.Pawn,
            first.Raid.State.InteractorCall(first.Player, FunctionNames.ClientOpenUiInteractionScreen, arc.FrameInteraction, Arcs.PartInteractionClass).Write)));
        Assert.DoesNotContain(second.Sent, bunch => bunch is { Channel: ChannelLayout.Pawn, PayloadBits: > 0 } && second.Member.Inventory.OpenLoot is not null);
        scene.Run(Tick);
        Assert.Equal([ItemContainerSoundState.Opening, ItemContainerSoundState.Opened], Sounds(scene, second));

        // One item a second, after the delay of a wreck's first search.
        int revealed = 0;
        while (revealed < items.Count)
        {
            int before = revealed;
            scene.RunUntil(() => Shown(inventory) > before, 3);
            revealed++;
            Assert.Equal(revealed, Shown(inventory));
            Assert.InRange(scene.Now - opened - Settings.RevealDelaySeconds - (revealed * ItemRevealTime.Default.Seconds), -0.001, 3 * Tick);
        }

        scene.Run(3 * Tick);
        Assert.Equal([ItemContainerSoundState.Opening, ItemContainerSoundState.Opened, ItemContainerSoundState.OpenedSearching, ItemContainerSoundState.Opened], Sounds(scene, second));

        // The client's requests name the container by the ARC's id, never by its place among the player's.
        int place = inventory.OpenLoot!.Value;
        Assert.False(inventory.Apply(RaidEndTests.Move(place, 0, inventory.Backpack, Free(inventory))));
        for (ushort slot = 0; slot < items.Count; slot++)
        {
            ushort free = Free(inventory);
            scene.Input(first, inventory: RaidEndTests.Move(id, slot, inventory.Backpack, free));
            Assert.Equal(items[slot]!.Id, inventory.Containers[inventory.Backpack].Items[free]?.Id);
            scene.Run(Tick);
        }

        // Closed empty, it is done with for everyone and its part is gone; it goes 30 s after the death, or a multiple.
        scene.Clear();
        scene.Input(first, request: MenuClosed);
        scene.Run(4 * Tick);
        Assert.Null(inventory.OpenLoot);
        Assert.Equal(CurrentInteractionState.SuccessDisabled, loot.ViewOf(new WreckPart(arc.Index, 0)).State);
        Assert.Equal([ItemContainerSoundState.None], Sounds(scene, second));
        Assert.Equal([0], Service(scene.Arcs, arc).RemovedParts);
        Assert.Empty(ArcDebrisContainersOf(scene.Arcs.DeathState(arc), arc).RemovedParts);
        Assert.Contains(first.Sent, bunch => Same(bunch, Bunches.Actor(ChannelLayout.Pawn,
            first.Raid.State.InteractorCall(first.Player, FunctionNames.ClientEndInteractionSuccessfullyImplementation, arc.FrameInteraction, Arcs.PartInteractionClass).Write)));
        scene.Press(second);
        scene.Run(1);
        Assert.Null(second.Member.Inventory.OpenLoot);
        scene.RunUntil(() => scene.Arcs.All[arc.Index].Destroyed, 40);
        Assert.InRange(scene.Now - scene.DiedAt, 30, 30 + (4 * Tick));
        scene.Run(1);
        Assert.All(scene.Players, player => Assert.Contains(player.Sent, bunch => bunch.Channel == scene.Channel(player) && bunch.CloseReason == Bunches.Destroyed));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_wreck_is_free_again_once_its_searcher_is_dropped(bool halfChanged)
    {
        Scene scene = new(Arcs.Wasp);
        scene.Press(scene.First);
        scene.RunUntil(() => scene.First.Member.Inventory.OpenLoot is not null, 2);
        Assert.Equal(42, scene.Loot.HolderOf(new WreckPart(scene.Arc.Index, 0)));

        // A failure may leave the inventory without the wreck the player's loot still has open.
        if (halfChanged)
        {
            scene.First.Member.Inventory.CloseWorldContainer();
            Assert.Single(Assert.Throws<AggregateException>(() => scene.First.Channels.Closed()).InnerExceptions);
        }
        else
        {
            scene.First.Channels.Closed();
        }

        Assert.Null(scene.Loot.HolderOf(new WreckPart(scene.Arc.Index, 0)));
        Assert.Equal(CurrentInteractionState.SuccessIdle, scene.Loot.ViewOf(new WreckPart(scene.Arc.Index, 0)).State);
    }

    [Theory]
    [InlineData(0.5)]
    [InlineData(1)]
    public void Everyone_hears_a_wreck_searched_as_loud_as_its_player_searches(double volume)
    {
        Scene scene = new(Arcs.Wasp);
        scene.First.Member.LootReveal = new LootRevealModifiers(Volume: volume);
        scene.Clear();
        scene.Press(scene.First);
        scene.RunUntil(() => scene.First.Member.Inventory.OpenLoot is not null, 2);
        scene.Run(Tick);
        Assert.All(scene.Players, player =>
        {
            double[] volumes = [.. Blocks(scene, player).Where(block => block.Guid == scene.Arc.ItemContainer).Select(block => ArcItemContainer.ReadSoundBlock(block.Content).Volume)];
            Assert.NotEmpty(volumes);
            Assert.All(volumes, heard => Assert.Equal(volume, heard));
        });
    }

    [Fact]
    public void One_player_at_a_time_searches_a_wreck_and_the_next_reveals_what_was_left_on_their_own()
    {
        Scene scene = new(Arcs.Hornet);
        (ScriptedPlayer first, ScriptedPlayer second) = (scene.First, scene.Second);
        scene.Press(first);
        scene.RunUntil(() => first.Member.Inventory.OpenLoot is not null, 2);

        // Held by the first player, it does not open for the second.
        scene.Press(second);
        scene.Run(1);
        Assert.Null(second.Member.Inventory.OpenLoot);
        Assert.Equal(42, scene.Loot.HolderOf(new WreckPart(scene.Arc.Index, 0)));

        // The first takes one item and closes; the rest stays, as does the wreck.
        RaidInventory inventory = first.Member.Inventory;
        scene.RunUntil(() => Shown(inventory) == inventory.LootItems.Count, 10);
        int id = ArcWreckLoot.ContainerId(scene.Arc.Index, 0);
        scene.Input(first, inventory: RaidEndTests.Move(id, 0, inventory.Backpack, Free(inventory)));
        scene.Input(first, request: MenuClosed);
        scene.Run(2 * Tick);
        Assert.Null(inventory.OpenLoot);
        Assert.Equal(CurrentInteractionState.SuccessIdle, scene.Loot.ViewOf(new WreckPart(scene.Arc.Index, 0)).State);
        Assert.Empty(Service(scene.Arcs, scene.Arc).RemovedParts);

        // The second opens the same container and reveals the rest from the start, without the delay of a first search.
        scene.Press(second);
        scene.RunUntil(() => second.Member.Inventory.OpenLoot is not null, 2);
        double opened = scene.Now;
        RaidInventory other = second.Member.Inventory;
        Assert.Null(other.LootItems[0]);
        Assert.Equal((uint)id ^ 0x80000000UL, OpenContainerId(other));
        int left = other.LootItems.Count(item => item is not null);
        Assert.Equal(0, Shown(other));
        scene.RunUntil(() => Shown(other) == left, 10);
        Assert.InRange(scene.Now - opened - (left * ItemRevealTime.Default.Seconds), -0.001, 3 * Tick);

        // The first saw every item already.
        scene.Input(second, request: MenuClosed);
        scene.Run(2 * Tick);
        scene.Press(first);
        scene.RunUntil(() => inventory.OpenLoot is not null, 2);
        Assert.Equal(left, Shown(inventory));
        scene.Input(first, request: MenuClosed);

        // Partly looted, it outlives the time an empty one goes.
        scene.Run(35);
        Assert.False(scene.Arcs.All[scene.Arc.Index].Destroyed);
        Assert.True(scene.Arcs.WreckSearchable(scene.Arc));
    }

    [Fact]
    public void A_search_ends_on_movement_and_an_open_wreck_when_its_player_walks_off_or_disconnects()
    {
        Scene scene = new(Arcs.Wasp);
        ScriptedPlayer first = scene.First;
        scene.Press(first);
        Assert.Equal(42, scene.Loot.HolderOf(new WreckPart(scene.Arc.Index, 0)));
        scene.Input(first, forward: 1);
        scene.Serve(first);
        Assert.Null(scene.Loot.HolderOf(new WreckPart(scene.Arc.Index, 0)));
        scene.Run(1);
        Assert.Null(first.Member.Inventory.OpenLoot);
        Assert.Null(scene.Loot.HolderOf(new WreckPart(scene.Arc.Index, 0)));
        Assert.Equal(CurrentInteractionState.Idle, scene.Loot.ViewOf(new WreckPart(scene.Arc.Index, 0)).State);

        scene.Press(first);
        scene.RunUntil(() => first.Member.Inventory.OpenLoot is not null, 2);
        scene.Offset = new Vector3D(250, 0, 0);
        scene.Run(3 * Tick);
        Assert.Null(first.Member.Inventory.OpenLoot);
        Assert.Equal(CurrentInteractionState.SuccessIdle, scene.Loot.ViewOf(new WreckPart(scene.Arc.Index, 0)).State);

        scene.Offset = default;
        scene.Run(3 * Tick);
        scene.Press(first);
        scene.RunUntil(() => first.Member.Inventory.OpenLoot is not null, 2);
        first.Channels.Closed();
        Assert.Null(first.Member.Inventory.OpenLoot);
        Assert.Null(scene.Loot.HolderOf(new WreckPart(scene.Arc.Index, 0)));
    }

    [Fact]
    public void A_client_that_missed_many_sounds_of_a_wreck_gets_only_the_latest()
    {
        Scene scene = new(Arcs.Hornet);
        scene.Clear();
        for (int search = 0; search < 100; search++)
        {
            scene.Loot.SetSound(new WreckPart(scene.Arc.Index, 0), ItemContainerSoundState.Opening);
            scene.Loot.SetSound(new WreckPart(scene.Arc.Index, 0), ItemContainerSoundState.Opened);
        }

        scene.Run(2 * Tick);
        List<ItemContainerSoundState> heard = Sounds(scene, scene.First);
        Assert.Equal(8, heard.Count);
        Assert.Equal(ItemContainerSoundState.Opened, heard[^1]);
    }

    [Fact]
    public void A_wreck_that_comes_back_into_range_shows_how_its_search_stands()
    {
        Scene scene = new(Arcs.Wasp);
        ScriptedPlayer first = scene.First;
        scene.Press(first);
        scene.RunUntil(() => first.Member.Inventory.OpenLoot is not null, 2);
        scene.Input(first, request: MenuClosed);
        scene.Run(2 * Tick);
        ArcWreckView view = scene.Loot.ViewOf(new WreckPart(scene.Arc.Index, 0));
        Assert.Equal((CurrentInteractionState.SuccessIdle, true, true, null), (view.State, view.FirstOpenedAt is not null, view.Searched, view.OpenedAt));

        scene.Offset = new Vector3D(scene.Arc.Class.NetCullDistance + 5000, 0, 0);
        scene.RunUntil(() => !first.Channels.HasArc(scene.Arc.Index), 5);
        scene.Offset = default;
        scene.Clear();
        scene.RunUntil(() => first.Channels.HasArc(scene.Arc.Index), 10);
        scene.Run(1);
        Dictionary<string, object?> shown = Interaction(scene, first);
        Assert.Equal((ulong)CurrentInteractionState.SuccessIdle, Convert.ToUInt64(shown[PropertyNames.CurrentInteractionState], System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(true, shown[PropertyNames.HasBeenOpened]);
        Assert.Equal(false, shown[PropertyNames.UseWaitDelayForAnimationNonLocal]);
        scene.Press(first);
        scene.RunUntil(() => first.Member.Inventory.OpenLoot is not null, 2);
    }

    [Fact]
    public void A_pop_s_wreck_is_searched_by_the_part_its_class_names()
    {
        Scene scene = new(Arcs.Pop);
        int part = Arcs.Pop.SearchedPart!.Value.PartId;
        Assert.Equal(3, part);
        Assert.Equal([new ArcDebrisContainer(ArcWreckLoot.ContainerId(scene.Arc.Index, part), part)], Service(scene.Arcs, scene.Arc).Containers);
        Assert.Equal(ComponentOrStyle.Style(scene.Arc.Guid, (ushort)part), Interaction(scene, scene.First)[PropertyNames.ProxyPromptComponentOrStyle]);
        scene.Press(scene.First);
        scene.RunUntil(() => scene.First.Member.Inventory.OpenLoot is not null, 2);
        Assert.Equal((uint)ArcWreckLoot.ContainerId(scene.Arc.Index, part) ^ 0x80000000UL, OpenContainerId(scene.First.Member.Inventory));
        Assert.Contains(scene.Loot.Items(new WreckPart(scene.Arc.Index, 0)), item => item!.AssetIndex == TestGameData.Data.Items.ByTechnicalName["DA_Item_Salvage_PopPart"].UsableIndex);
    }

    [Fact]
    public void A_wreck_goes_once_its_last_part_is_left_empty()
    {
        ArcWreckLoot loot = new(Settings, 7);
        loot.Died(0, Arcs.Leaper.EnemyType, 10, 2);
        foreach (int part in (int[])[1, 0])
        {
            Assert.False(loot.Emptied(0));
            Assert.Empty(loot.TakeRemovals(1000));
            Assert.True(loot.TryHold(new WreckPart(0, part), 42));
            loot.Open(new WreckPart(0, part), 0);
            loot.Close(new WreckPart(0, part), 42, [null], 20);
        }

        Assert.True(loot.Emptied(0));
        Assert.Equal([0], loot.TakeRemovals(10 + 30));
    }

    [Fact]
    public void An_arc_without_a_list_of_its_own_holds_the_default_and_a_raid_s_seed_decides()
    {
        ArcWreckLoot loot = new(Settings, 7);
        loot.Died(0, "DA_EnemyType_Unlisted", 10);
        loot.Died(1, Arcs.Wasp.EnemyType, 10);
        HashSet<int> listed = [.. Settings.Default.Guaranteed.Concat(Settings.Default.Extra).Select(entry => entry.Item.UsableIndex)];
        Assert.NotEmpty(loot.Items(new WreckPart(0, 0)));
        Assert.All(loot.Items(new WreckPart(0, 0)), item => Assert.Contains(item!.AssetIndex, listed));
        ArcWreckLoot same = new(Settings, 7);
        same.Died(1, Arcs.Wasp.EnemyType, 50);
        Assert.Equal(loot.Items(new WreckPart(1, 0)).Select(item => (item!.AssetIndex, item.Amount)), same.Items(new WreckPart(1, 0)).Select(item => (item!.AssetIndex, item.Amount)));

        // Emptied a while after the death, it goes at the next multiple of the step.
        Assert.True(loot.TryHold(new WreckPart(1, 0), 42));
        Assert.False(loot.TryHold(new WreckPart(1, 0), 43));
        loot.Open(new WreckPart(1, 0), 0);
        loot.Close(new WreckPart(1, 0), 42, [null, null], 10 + 31);
        Assert.True(loot.Emptied(1));
        Assert.False(loot.TryHold(new WreckPart(1, 0), 43));
        Assert.Empty(loot.TakeRemovals(10 + 59.9));
        Assert.Equal([1], loot.TakeRemovals(10 + 60));
        Assert.Empty(loot.TakeRemovals(1000));
    }

    [Fact]
    public void Switched_off_wrecks_name_no_container_and_cannot_be_searched()
    {
        ArcWreckLoot loot = new(Settings with { Enabled = false }, 7);
        WorldArcs arcs = new ArcYard { Moves = false, WreckLoot = loot }.Build();
        WorldArc arc = arcs.Spawn(Arcs.Wasp, new Vector3D(0, 0, 1000), default)!;
        ArcMeetings.Kill(arcs, arc);
        Assert.False(arcs.WreckSearchable(arc));
        Assert.Null(arcs.ByWreckInteraction(arc.FrameInteraction));
        Assert.False(loot.TryHold(new WreckPart(arc.Index, 0), 42));
        Assert.Empty(Service(arcs, arc).Containers);
    }

    private static ArcDebrisContainers Service(WorldArcs arcs, WorldArc arc) => ArcDebrisContainersOf(arcs.State(arc), arc);

    private static ArcDebrisContainers ArcDebrisContainersOf(IReadOnlyDictionary<int, PendulumSlot> state, WorldArc arc)
    {
        PendulumSlot slot = state[arc.Class.Blackboard.InitialState.Single(variable => ArcDebrisContainers.Describes(variable.DescriptorId)).Slot];
        return ArcDebrisContainers.FromValue(slot.DescriptorId!.Value, slot.Value);
    }

    // The sounds of a wreck's search a client got since its list of bunches was cleared.
    private static List<ItemContainerSoundState> Sounds(Scene scene, ScriptedPlayer player) =>
        [.. Blocks(scene, player).Where(block => block.Guid == scene.Arc.ItemContainer).Select(block => ArcItemContainer.ReadSoundBlock(block.Content).Sound)];

    // What the client's first bunch with a wreck's search interaction shows on it.
    private static Dictionary<string, object?> Interaction(Scene scene, ScriptedPlayer player) =>
        new PropertyCodec(new ValueCodec(GameReplication.Catalog, [KnownEnums.NetRole, DoorClasses.InteractionState], new Dictionary<ulong, string> { [scene.Arc.Guid] = Arcs.ActorClass }))
            .Decode(new PropertyLayout(GameReplication.Catalog, ClassPaths.LootInteractionComponent), Blocks(scene, player).First(block => block.Guid == scene.Arc.FrameInteraction).Content,
                swapActorRoles: false);

    // The subobject blocks of an ARC's search a client got: whole bunches of them, and the one after the actor's in its death.
    private static IEnumerable<StableSubobjectContent> Blocks(Scene scene, ScriptedPlayer player)
    {
        foreach (ChannelBunch bunch in player.Sent.Where(bunch => bunch is { Opened: false, CloseReason: null, PackageExports: false, Sequence: not null } && bunch.Channel == scene.Channel(player)))
        {
            BitReader reader = new(bunch.Payload, bunch.PayloadBits);
            List<StableSubobjectContent> blocks = [];
            try
            {
                while (reader.Remaining > 0)
                {
                    blocks.Add(StableSubobjectContent.Read(reader));
                }
            }
            catch (InvalidPacketException)
            {
                // The death starts with the actor's own block.
                reader = new BitReader(bunch.Payload, bunch.PayloadBits);
                ActorContentBlock.Read(reader);
                blocks = [StableSubobjectContent.Read(reader)];
            }

            foreach (StableSubobjectContent block in blocks)
            {
                yield return block;
            }
        }
    }

    // The id of the open container as the client's blackboard has it.
    private static ulong OpenContainerId(RaidInventory inventory)
    {
        PendulumArrayValue containers = inventory.Blackboard.Values.OfType<PendulumArrayValue>().Single(value => value.Field == InventoryBlackboard.ContainersField);
        return containers.Elements[^1].Values.OfType<PendulumIntegerValue>().Single(value => value.Field == InventoryBlackboard.ContainerIdField).Value;
    }

    private static int Shown(RaidInventory inventory) => Enumerable.Range(0, inventory.LootItems.Count)
        .Count(slot => inventory.LootItems[slot] is not null && inventory.LootSearchStatuses?[slot] is null or ItemSearchStatus.Shown && inventory.LootItems[slot] is not null);

    private static ushort Free(RaidInventory inventory) =>
        (ushort)Enumerable.Range(0, inventory.Containers[inventory.Backpack].Items.Count).First(slot => inventory.Containers[inventory.Backpack].Items[slot] is null);

    private static bool Same(ChannelBunch bunch, ChannelBunch expected) =>
        !bunch.PackageExports && bunch.Channel == expected.Channel && bunch.PayloadBits == expected.PayloadBits
        && bunch.Payload.AsSpan(0, expected.Payload.Length).SequenceEqual(expected.Payload);

    // A wide floor under a place that ARCs and their wrecks lie on.
    internal static MapCollision Floor(Vector3D at)
    {
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        builder.AddPlacement(builder.AddBody(SyntheticMaps.Body("floor", boxes: [SyntheticMaps.Box(new Vector3(10000, 10000, 10))])), cell,
            SyntheticMaps.At(at.X, at.Y, at.Z - 105),
            CollisionChannelMask.Of(GameCollisionChannels.Minion) | CollisionChannelMask.Of(GameCollisionChannels.PlayerPawn) | CollisionChannelMask.Of(CollisionChannel.Pawn));
        return builder.Build();
    }

    // Two players beside an ARC that was just destroyed; they stay with its wreck wherever it falls.
    private sealed class Scene
    {
        // The channel each client got the ARC on last.
        private readonly Dictionary<ScriptedPlayer, int> _channels = [];

        public Scene(ArcClass type)
        {
            Vector3D at = new ScriptedPlayer().Member.Spawn.Location;
            First = new ScriptedPlayer(loadout: InventoryTests.StandardLoadout(), collision: Floor(at));
            Second = new ScriptedPlayer(First, 43);
            Array.ForEach(Players, player => player.Possess());
            Now = 100;
            for (uint frame = 30; Now < 116; frame += 3)
            {
                Now += 0.3;
                foreach (ScriptedPlayer player in Players)
                {
                    player.Input(frame, frame + 3, position: at);
                    player.Service(Now);
                }
            }

            // Held at rest: a Pop would run at the players and blow itself up.
            Arc = Arcs.Spawn(type, at with { Z = at.Z + 200 }, default)!;
            Assert.Equal(AdminRefusal.None, First.Operator.ForceArcAlertness(Arc.Index, ArcAiState.Idle, null));
            Run(2);
            foreach (ScriptedPlayer player in Players)
            {
                Assert.True(player.Channels.HasArc(Arc.Index));
            }

            Assert.False(Arcs.WreckSearchable(Arc));
            Assert.True(Arcs.Kill(Arc));
            DiedAt = Now;
            Clear();
            Run(1);
            Assert.True(Arcs.WreckSearchable(Arc));
        }

        public ScriptedPlayer First { get; }

        public ScriptedPlayer Second { get; }

        public ScriptedPlayer[] Players => [First, Second];

        public WorldArcs Arcs => First.Raid.Arcs;

        public ArcWreckLoot Loot => Arcs.WreckLoot!;

        public WorldArc Arc { get; }

        public double Now { get; private set; }

        public double DiedAt { get; }

        // Where the players stand from the wreck.
        public Vector3D Offset { get; set; }

        public void Clear()
        {
            Array.ForEach(Players, player => player.Sent.Clear());
        }

        public void Input(ScriptedPlayer player, ulong? press = null, int request = PendulumInput.PressRequest, InventoryCommand? inventory = null, sbyte? forward = null)
        {
            uint frame = player.Channels.InputFrame!.Value;
            Vector3D wreck = Arcs.WreckLocation(Arc);
            ulong? target = press ?? (request == PendulumInput.PressRequest ? null : 0UL);
            player.Input(frame, frame + 3, target, Arc.FrameInteraction, new Vector3D(wreck.X + Offset.X, wreck.Y + Offset.Y, wreck.Z + Offset.Z), inventory, forward: forward, request: request);
        }

        // Services one player a tick later, without another input.
        public void Serve(ScriptedPlayer player)
        {
            Now += Tick;
            player.Service(Now);
        }

        // Presses on the wreck anew (the button is let go first, or it counts as held) and returns when.
        public double Press(ScriptedPlayer player, ulong? interaction = null)
        {
            Input(player, 0, PendulumInput.LastInteractionSuccessfulFlag);
            Input(player, interaction ?? Arc.FrameInteraction);
            Serve(player);
            return Now;
        }

        public void Run(double seconds) => RunUntil(null, seconds);

        public void RunUntil(Func<bool>? done, double seconds)
        {
            for (int step = (int)Math.Round(seconds / Tick); step > 0; step--)
            {
                Now += Tick;
                foreach (ScriptedPlayer player in Players)
                {
                    Input(player);
                    player.Service(Now);
                    Note(player);
                }

                if (done?.Invoke() == true)
                {
                    return;
                }
            }

            Assert.True(done is null, "it did not happen in time");
        }

        public int Channel(ScriptedPlayer player) => _channels[player];

        // Remembers the channel of a bunch that opens one for the ARC.
        private void Note(ScriptedPlayer player)
        {
            foreach (ChannelBunch bunch in player.Sent.Where(bunch => bunch is { Opened: true, CloseReason: null, MustBeMapped: true }))
            {
                BitReader reader = new(bunch.Payload, bunch.PayloadBits);
                MustMapGuids.Read(reader);
                if (NetGuid.Read(reader) == Arc.Guid)
                {
                    _channels[player] = bunch.Channel;
                }
            }
        }
    }
}
