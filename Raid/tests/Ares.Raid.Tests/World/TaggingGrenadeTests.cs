using Ares.Raid.World.Actors;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>Tagging Grenade support, squad-only marks, expiry, and replication layout.</summary>
public sealed class TaggingGrenadeTests
{
    private const string ItemName = "DA_Item_Throwable_TaggingGrenade";
    private const string ActorPath = "/Game/Pioneer/Items/Throwable/TaggingGrenade/BP_WItem_Throwable_TaggingGrenade.BP_WItem_Throwable_TaggingGrenade_C";

    private static ThrowableDefinition Definition(double range = 1200, double duration = 10) => new(
        ItemName,
        "/Game/Pioneer/Items/Throwable/TaggingGrenade/BP_Item_Throwable_TaggingGrenade.BP_Item_Throwable_TaggingGrenade_C",
        537092188,
        ActorPath,
        RemoteTrigger: false,
        ThrowingDuration: 1,
        MaxLaunchVelocity: 2160,
        LowestLaunchVelocityFactor: 0.05,
        SpawnOnThrow: true,
        TriggerType: "Start",
        FuseSeconds: 3)
    {
        Tagging = range > 0 && duration > 0 ? new ThrowableTagging(range, duration) : null,
    };

    [Fact]
    public void IsTagging_and_IsSupported_require_positive_range_and_duration()
    {
        ThrowableDefinition valid = Definition();
        Assert.True(WorldGrenades.IsTagging(valid));
        Assert.True(WorldGrenades.IsSupported(valid));

        ThrowableDefinition missing = Definition(0, 0);
        Assert.False(WorldGrenades.IsTagging(missing));
        Assert.False(WorldGrenades.IsSupported(missing));

        ThrowableDefinition noDuration = valid with { Tagging = new ThrowableTagging(1200, 0) };
        Assert.False(WorldGrenades.IsTagging(noDuration));
        Assert.False(WorldGrenades.IsSupported(noDuration));

        ThrowableDefinition noRange = valid with { Tagging = new ThrowableTagging(0, 10) };
        Assert.False(WorldGrenades.IsTagging(noRange));
        Assert.False(WorldGrenades.IsSupported(noRange));
    }

    [Fact]
    public void ThrownItems_and_GrenadeBunches_use_TaggingGrenadeWorldItem_layout()
    {
        ThrownItem item = Assert.IsType<ThrownItem>(ThrownItems.Of(ItemName));
        Assert.Equal(ClassPaths.TaggingGrenadeWorldItem, item.ActorClass);
        Assert.Equal(FunctionNames.MulticastDestroyReason, item.EndCall);
        Assert.Equal(0UL, item.EndReason);

        ThrowableDefinition definition = Definition();
        ReplicationContext replication = new ScriptedPlayer().Worlds.Current!.State.Replication;
        GrenadeBunches bunches = new(replication, state: null, [definition]);
        RaidGrenade grenade = new(0, new RoundShooter(1, 100, 0, default, Vanished: false), definition, thrownAt: 1, fuseSeconds: 3, new Vector3D(10, 20, 30), default, default);

        Assert.True(GrenadeBunches.ShowsEnd(grenade));
        ChannelBunch? end = bunches.EndBunch(grenade, channel: 5);
        Assert.NotNull(end);

        BitReader reader = new(end.Payload, end.PayloadBits);
        ActorContentBlock block = ActorContentBlock.Read(reader);
        (string function, Dictionary<string, object?> parameters) = replication.Calls().ReadCall(ClassPaths.TaggingGrenadeWorldItem, block, RpcDirection.Multicast);
        Assert.Equal(FunctionNames.MulticastDestroyReason, function);
        Assert.Equal(0UL, parameters[PropertyNames.DestructionTriggerType]);
    }

    [Fact]
    public void Detonation_marks_caught_opponents_for_squad_only_and_expires()
    {
        ScriptedPlayer thrower = new(loadout: InventoryTests.StandardLoadout(), party: [42, 43]);
        thrower.Possess();
        ScriptedPlayer squadmate = new(thrower, 43, reserved: true);
        squadmate.Possess();
        ScriptedPlayer enemy = new(thrower, 44);
        enemy.Possess();
        ScriptedPlayer farEnemy = new(thrower, 45);
        farEnemy.Possess();

        Vector3D origin = thrower.Member.Spawn.Location;
        double at = 100;
        (_, at) = thrower.Settle(30, at, origin);
        (_, _) = squadmate.Settle(30, at, origin with { X = origin.X + 100 });
        (_, _) = enemy.Settle(30, at, origin with { X = origin.X + 300 });
        (_, _) = farEnemy.Settle(30, at, origin with { X = origin.X + 5000 });

        ThrowableDefinition tagging = Definition(range: 1000, duration: 8);
        thrower.Raid.Grenades.Drop(new RoundShooter(thrower.Member.Id, 0, thrower.Player.Pawn, origin, Vanished: false), tagging, ItemName, origin, default, radius: 10, now: thrower.Raid.WorldSeconds(at));
        thrower.Raid.Grenades.Tick(thrower.Raid.WorldSeconds(at + 3.1));

        double detonatedAt = thrower.Raid.WorldSeconds(at + 3.1);
        Assert.True(enemy.Member.IsTagged(detonatedAt));
        Assert.False(farEnemy.Member.IsTagged(detonatedAt));
        Assert.False(thrower.Member.IsTagged(detonatedAt));
        Assert.False(squadmate.Member.IsTagged(detonatedAt));

        IReadOnlyList<ShooterTag> throwerTags = thrower.Member.ActiveShooterTags(detonatedAt);
        IReadOnlyList<ShooterTag> squadmateTags = squadmate.Member.ActiveShooterTags(detonatedAt);
        IReadOnlyList<ShooterTag> enemyTags = enemy.Member.ActiveShooterTags(detonatedAt);

        Assert.Contains(throwerTags, tag => tag.VictimPlayerId == enemy.Member.Id);
        Assert.Contains(squadmateTags, tag => tag.VictimPlayerId == enemy.Member.Id);
        Assert.DoesNotContain(throwerTags, tag => tag.VictimPlayerId == farEnemy.Member.Id);
        Assert.Empty(enemyTags);

        // Marks expire cleanly after TagDuration.
        double expiredAt = detonatedAt + 8.1;
        Assert.False(enemy.Member.IsTagged(expiredAt));
        Assert.Empty(thrower.Member.ActiveShooterTags(expiredAt));
        Assert.Empty(squadmate.Member.ActiveShooterTags(expiredAt));
    }
}
