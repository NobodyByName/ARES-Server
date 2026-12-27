using Ares.Common.Game.Inventory;
using Ares.Common.Game.Players;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Assets;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>Synthetic unit tests for standard timed grenade throwing, flight, bounces, detonation, and <c>AGrenadeWorldItem</c> replication.</summary>
public sealed class GrenadeTests
{
    private static readonly RoundShooter s_owner = new(1, 100, 1, new Vector3D(0, 0, 100), false);

    private static ThrowableDefinition HeGrenade(
        double throwingDuration = 1,
        double maxLaunchVelocity = 2160,
        double lowestLaunchVelocityFactor = 0.05,
        bool spawnOnThrow = true) => new(
        "DA_Item_HEGrenade",
        "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/BP_Item_HEGrenade.BP_Item_HEGrenade_C",
        787027311,
        "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/BP_WItem_HEGrenade.BP_WItem_HEGrenade_C",
        RemoteTrigger: false,
        ThrowingDuration: throwingDuration,
        MaxLaunchVelocity: maxLaunchVelocity,
        LowestLaunchVelocityFactor: lowestLaunchVelocityFactor,
        SpawnOnThrow: spawnOnThrow,
        TriggerType: "Start",
        FuseSeconds: 3,
        Blast: new JumpMineBlast(
            new BlastArea("GETT_HEGrenade_C", 750, [], true),
            true,
            [],
            new ArcAttackDamage(ArcDamageType.Explosive, 80)));

    private static ReplicationContext CreateReplication() => new(
        GameReplication.Catalog,
        [KnownEnums.NetRole, KnownEnums.WorldItemTrigger, HatchClasses.CollisionEnum],
        new Dictionary<ulong, string>());

    [Fact]
    public void Standard_timed_filter_accepts_he_grenade_and_rejects_non_timed()
    {
        ThrowableDefinition he = HeGrenade();
        Assert.True(WorldGrenades.IsStandardTimed(he));
        Assert.False(WorldGrenades.IsStandardTimed(he with { TriggerType = "Impact" }));
        Assert.False(WorldGrenades.IsStandardTimed(he with { TriggerType = "Manual" }));
        Assert.False(WorldGrenades.IsStandardTimed(he with { FuseSeconds = null }));
        Assert.False(WorldGrenades.IsStandardTimed(he with { MaxLaunchVelocity = 0 }));
        Assert.False(WorldGrenades.IsStandardTimed(he with { Blast = null }));
    }

    [Fact]
    public void Hand_item_use_charges_while_held_and_uses_throwing_duration_as_cooldown()
    {
        ThrowableDefinition he = HeGrenade(throwingDuration: 1.5);
        HandItemUse? use = HandItemUse.Of(new ItemTraits(145) { Throwable = he });
        Assert.NotNull(use);
        Assert.True(use.Consumes);
        Assert.Equal(double.PositiveInfinity, use.HoldDuration);
        Assert.False(use.Completes(1000));
        Assert.Equal(1.5, use.Cooldown);
        Assert.Equal(he, use.Throwable);

        Assert.Null(HandItemUse.Of(new ItemTraits(146) { Throwable = he with { TriggerType = "Impact" } }));
    }

    [Fact]
    public void Throw_applies_charge_upward_boost_ground_velocity_and_detonates_once_at_fuse()
    {
        List<RaidGrenade> detonated = [];
        GrenadeRules rules = GrenadeRules.Default;
        WorldGrenades grenades = new(collision: null, rules, detonated.Add);
        ThrowableDefinition he = HeGrenade(maxLaunchVelocity: 2000);

        RaidGrenade thrown = grenades.Throw(
            s_owner,
            he,
            new Vector3D(0, 0, 200),
            new Vector3D(1, 0, 0),
            10.0,
            chargeFactor: 0.5,
            groundVelocity: new Vector3D(150, -50, 999));

        Assert.Equal(1150, thrown.Velocity.X, precision: 3);
        Assert.Equal(-50, thrown.Velocity.Y, precision: 3);
        Assert.Equal(450, thrown.Velocity.Z, precision: 3);
        Assert.Equal(3.0, thrown.FuseSeconds);

        grenades.Tick(11.0);
        Assert.False(thrown.Detonated);
        Assert.Empty(detonated);
        Assert.True(thrown.Location.X > 1000);
        Assert.True(thrown.Location.Y < 0);

        grenades.Tick(13.0);
        Assert.True(thrown.Detonated);
        Assert.Equal(13.0, thrown.DetonatedAt);
        Assert.Equal(default, thrown.Velocity);
        Assert.Single(detonated);

        grenades.Tick(15.0);
        Assert.Single(detonated);
    }

    [Fact]
    public void Shoulder_spawn_is_offset_right_forward_and_up_from_body()
    {
        GrenadeRules rules = GrenadeRules.Default;
        Vector3D body = new(100, 200, 50);

        Vector3D east = WorldGrenades.ShoulderSpawn(body, new Vector3D(1, 0, 0), rules);
        Assert.Equal(body.X + rules.ShoulderForward, east.X, precision: 3);
        Assert.Equal(body.Y + rules.ShoulderRight, east.Y, precision: 3);
        Assert.Equal(body.Z + rules.ShoulderUp, east.Z, precision: 3);

        Vector3D north = WorldGrenades.ShoulderSpawn(body, new Vector3D(0, 1, 0), rules);
        Assert.Equal(body.X - rules.ShoulderRight, north.X, precision: 3);
        Assert.Equal(body.Y + rules.ShoulderForward, north.Y, precision: 3);
        Assert.Equal(body.Z + rules.ShoulderUp, north.Z, precision: 3);
    }

    [Fact]
    public void Grenade_bunches_encode_open_movement_and_explode_for_grenade_world_item()
    {
        Assert.Equal(ClassPaths.GrenadeWorldItem, GrenadeBunches.ActorClass);
        Assert.NotEqual(JumpMines.ActorClass, GrenadeBunches.ActorClass);

        ReplicationContext replication = CreateReplication();
        ThrowableDefinition he = HeGrenade();
        GrenadeBunches bunches = new(replication, state: null, [he]);
        WorldGrenades grenades = new(collision: null, GrenadeRules.Default, _ => { });
        RaidGrenade thrown = grenades.Throw(s_owner, he, new Vector3D(10, 20, 30), new Vector3D(1, 0, 0), 0);

        ulong archetype = bunches.Archetype(thrown);
        ChannelBunch export = bunches.ExportBunch(archetype);
        Assert.Equal(0, export.Channel);

        ChannelBunch open = bunches.OpenBunch(thrown, channel: 100, sequence: 1, named: false);
        Assert.Equal(100, open.Channel);
        Assert.True(open.Opened);

        BitReader reader = new(open.Payload, open.PayloadBits);
        if (open.MustBeMapped)
        {
            MustMapGuids.Read(reader);
        }

        Assert.Equal((GrenadeBunches.Guid(thrown.Index), archetype, 0UL), (NetGuid.Read(reader), NetGuid.Read(reader), NetGuid.Read(reader)));

        grenades.Tick(0.5);
        ChannelBunch move = bunches.MovementBunch(thrown, channel: 100);
        Assert.Equal(100, move.Channel);
        Assert.False(move.Opened);
        Assert.True(move.PayloadBits > 0);
        ActorContentBlock moveBlock = ActorContentBlock.Read(new BitReader(move.Payload, move.PayloadBits));
        Assert.True(moveBlock.PayloadBits > 0);

        ChannelBunch explode = bunches.ExplodeBunch(100);
        Assert.Equal(100, explode.Channel);
        (string function, Dictionary<string, object?> parameters) = replication.Calls().ReadCall(
            ClassPaths.GrenadeWorldItem,
            ActorContentBlock.Read(new BitReader(explode.Payload, explode.PayloadBits)),
            RpcDirection.Multicast);
        Assert.Equal(ArcGrenades.Destroy, function);
        Assert.Equal(ArcGrenades.Exploded, parameters[PropertyNames.DestructionTriggerType]);
    }

    [Fact]
    public void Evaluate_throw_charge_follows_curve_and_cancels_past_halfway_down()
    {
        FloatCurveKey[] curve =
        [
            new(0.0f, 0.0f, CurveInterpolation.Linear, 0, 0),
            new(1.0f, 1.0f, CurveInterpolation.Linear, 0, 0),
            new(2.0f, 0.0f, CurveInterpolation.Linear, 0, 0),
        ];
        ThrowableDefinition curved = HeGrenade() with { LaunchVelocityChargeCurve = curve };

        Assert.Null(RaidWeapons.EvaluateThrowCharge(curved, heldSeconds: 0.02, fallbackChargeSeconds: 0.75));
        Assert.Equal(0.5, RaidWeapons.EvaluateThrowCharge(curved, heldSeconds: 0.5, fallbackChargeSeconds: 0.75)!.Value, precision: 3);
        Assert.Equal(1.0, RaidWeapons.EvaluateThrowCharge(curved, heldSeconds: 1.0, fallbackChargeSeconds: 0.75)!.Value, precision: 3);
        // Past the peak at 1.0s, still >= 0.5 (half of peak) throws.
        Assert.Equal(0.6, RaidWeapons.EvaluateThrowCharge(curved, heldSeconds: 1.4, fallbackChargeSeconds: 0.75)!.Value, precision: 3);
        // Dropped back down past halfway cancels without throwing.
        Assert.Null(RaidWeapons.EvaluateThrowCharge(curved, heldSeconds: 1.6, fallbackChargeSeconds: 0.75));
        Assert.Null(RaidWeapons.EvaluateThrowCharge(curved, heldSeconds: 2.0, fallbackChargeSeconds: 0.75));
    }

    [Fact]
    public void Evaluate_throw_charge_falls_back_to_charge_timer_duration_then_rules()
    {
        ThrowableDefinition defaultTimer = HeGrenade();
        Assert.Equal(5, defaultTimer.ChargeTimerDuration);
        Assert.Equal(0.5, RaidWeapons.EvaluateThrowCharge(defaultTimer, heldSeconds: 2.5, fallbackChargeSeconds: 0.75)!.Value, precision: 3);

        ThrowableDefinition noTimer = HeGrenade() with { ChargeTimerDuration = 0 };
        Assert.Equal(0.5, RaidWeapons.EvaluateThrowCharge(noTimer, heldSeconds: 0.375, fallbackChargeSeconds: 0.75)!.Value, precision: 3);
    }

    [Fact]
    public void Thrown_from_follows_shoulder_swap_and_crouch()
    {
        Vector3D feet = new(100, 200, 50);
        double standingHalf = PlayerStartCapsule.Group.HalfHeight;
        double crouchedHalf = GroundContactParameters.CrouchedHalfHeight;

        Vector3D normal = GrapplingHookUse.ThrownFrom(feet, standingHalf, yawRadians: 0, shoulderSwapped: false);
        Vector3D swapped = GrapplingHookUse.ThrownFrom(feet, standingHalf, yawRadians: 0, shoulderSwapped: true);
        Vector3D crouched = GrapplingHookUse.ThrownFrom(feet, crouchedHalf, yawRadians: 0, shoulderSwapped: false);

        Assert.Equal(feet.Y + GrapplingHookParameters.ThrowSide, normal.Y, precision: 3);
        Assert.Equal(feet.Y - GrapplingHookParameters.ThrowSide, swapped.Y, precision: 3);
        Assert.Equal(standingHalf - crouchedHalf, normal.Z - crouched.Z, precision: 3);
        Assert.Equal(feet.Z + crouchedHalf + GrapplingHookParameters.ThrowHeight, crouched.Z, precision: 3);
    }

    [Fact]
    public void End_to_end_hold_release_consumes_one_grenade_and_deals_blast_damage()
    {
        Assert.SkipWhen(TestGameData.Data.Items.Throwables.IsEmpty, "The game data has no throwables.");
        ThrowableDefinition grenade = TestGameData.Data.Items.Throwables.First(WorldGrenades.IsStandardTimed);

        const ulong Ferro = 10;
        const ulong Unarmed = 20;
        const ulong Held = 30;
        const ulong Allowed = 1UL << 0;
        const ulong Primary = 1UL << 1;

        RaidInventory inventory = new(TestGameData.Items,
            HealingItemUseTests.AddBeltItem(WeaponTests.WithWeapons(), 0, grenade.AssetId, 2));
        ContainerItem?[] slots = [.. inventory.Containers[inventory.Loadout].Items];
        Guid id = inventory.Containers[inventory.Belt].Items[0]!.Id;
        Dictionary<Guid, ulong> objects = new()
        {
            [slots[InventoryBlackboard.Firearm1Slot]!.Id] = Ferro,
            [slots[InventoryBlackboard.UnarmedSlot]!.Id] = Unarmed,
            [id] = Held,
        };
        RaidWeapons weapons = new(inventory, TestGameData.Data)
        {
            GrenadeChargeSeconds = GrenadeRules.Default.ChargeSeconds,
        };

        // Draw the grenade into hand.
        for (uint frame = 30; frame < 100; frame++)
        {
            bool asked = frame >= 40;
            weapons.Apply(new WeaponInput(frame, Allowed, asked ? Held : 0, asked ? (byte)1 : (byte)0), objects);
        }

        // Hold fire for 0.5s, then release.
        uint releaseFrame = 100 + (uint)Math.Ceiling(0.5 / PawnBlackboard.TickSeconds);
        for (uint frame = 100; frame < releaseFrame; frame++)
        {
            weapons.Apply(new WeaponInput(frame, Allowed | Primary, Held, 1), objects);
        }

        weapons.Apply(new WeaponInput(releaseFrame, Allowed, Held, 1), objects);

        IReadOnlyList<ThrownGrenade> thrown = weapons.TakeThrownGrenades();
        ThrownGrenade released = Assert.Single(thrown);
        Assert.Equal(id, released.ItemId);
        Assert.Equal(1, inventory.Containers[inventory.Belt].Items.FirstOrDefault(item => item?.Id == id)?.Amount ?? 0);

        double targetHealth = 100;
        List<RaidGrenade> detonated = [];
        WorldGrenades world = new(collision: null, GrenadeRules.Default, g =>
        {
            detonated.Add(g);
            if (g.Definition.Blast is { Damage: { } damage })
            {
                targetHealth = Math.Max(0, targetHealth - damage.Amount);
            }
        });

        Vector3D thrownFrom = GrapplingHookUse.ThrownFrom(default, PlayerStartCapsule.Group.HalfHeight, yawRadians: 0, shoulderSwapped: false);
        Vector3D origin = new(thrownFrom.X + GrenadeRules.Default.ShoulderForward, thrownFrom.Y, thrownFrom.Z);
        RaidGrenade live = world.Throw(s_owner, released.Definition, origin, new Vector3D(1, 0, 0), now: 0, chargeFactor: released.ChargeFactor);
        Assert.False(live.Detonated);

        world.Tick(released.Definition.FuseSeconds!.Value);
        Assert.Single(detonated);
        Assert.True(live.Detonated);
        Assert.True(targetHealth < 100);
    }
}
