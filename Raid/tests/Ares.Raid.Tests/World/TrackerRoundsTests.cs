using Ares.Common.Game.Inventory;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.Tests.World;

/// <summary>Tracker Rounds hit-marking (<c>TaggingTime</c>) on players and ARCs.</summary>
public sealed class TrackerRoundsTests
{
    private const double TaggingSeconds = 5;

    [Fact]
    public void Player_mark_applies_extends_and_expires()
    {
        ScriptedPlayer player = new(loadout: InventoryTests.StandardLoadout());
        RaidPlayer member = player.Member;

        Assert.False(member.IsTagged(0));
        Assert.False(member.MarkTagged(0, 10));
        Assert.False(member.MarkTagged(-1, 10));
        Assert.False(member.MarkTagged(double.NaN, 10));
        Assert.False(member.IsTagged(10));

        Assert.True(member.MarkTagged(TaggingSeconds, 10));
        Assert.True(member.IsTagged(10));
        Assert.True(member.IsTagged(14.999));
        Assert.False(member.IsTagged(15));

        // Re-hitting before expiry extends the deadline without shortening it.
        Assert.True(member.MarkTagged(TaggingSeconds, 12));
        Assert.True(member.IsTagged(15));
        Assert.True(member.IsTagged(16.999));
        Assert.False(member.IsTagged(17));
    }

    [Fact]
    public void Firearm_stats_adds_tagging_time_from_upgrade()
    {
        FirearmDefinition baseGun = TestGameData.Items.Firearms[checked((ushort)TestGameData.Items.FerroI.UsableIndex)];
        WeaponModifiers trackerUpgrade = new(
            new Dictionary<WeaponStat, WeaponStatModifier>
            {
                [WeaponStat.TaggingTime] = new(Add: TaggingSeconds, AddMultiply: 1, Multiply: 1),
            },
            FiringMode: null,
            BlocksSprint: null,
            AiNoise: 0);
        FirearmDefinition trackerGun = baseGun with { Upgrades = [.. baseGun.Upgrades, trackerUpgrade] };

        Assert.Equal(0, FirearmStats.Of(baseGun, 0, []).TaggingSeconds);
        Assert.Equal(TaggingSeconds, FirearmStats.Of(trackerGun, 0, []).TaggingSeconds);
    }

    [Fact]
    public void Player_bullet_with_tagging_time_marks_victim_and_without_does_not()
    {
        ScriptedPlayer shooter = new(loadout: WeaponTests.WithWeapons());
        shooter.Possess();
        ScriptedPlayer victim = new(shooter, 43);
        victim.Possess();

        Vector3D at = victim.Member.Spawn.Location;
        HitResult result = new()
        {
            BlockingHit = true,
            Location = at,
            ImpactPoint = at,
            TraceStart = at with { X = at.X - 1000 },
            TraceEnd = at with { X = at.X + 1000 },
            BoneName = new NetworkName("spine_03", 0),
        };

        BulletHit plainHit = new BulletHit(shooter.Member.Id, FunctionNames.ServerHandleClientHitOnPawn, 1, BulletHitTarget.Player, victim.Player.Pawn, null, result, 19000, at, 10, victim.Member.Id)
            .FromHand(victim.Raid);
        Assert.NotNull(plainHit.Shot);
        Assert.NotNull(shooter.Raid.ApplyPlayerBullet(plainHit));
        Assert.False(victim.Member.IsTagged(shooter.Raid.WorldSeconds(10)));

        FirearmStats plainStats = plainHit.Shot.Stats;
        WeaponModifiers trackerUpgrade = new(
            new Dictionary<WeaponStat, WeaponStatModifier>
            {
                [WeaponStat.TaggingTime] = new(Add: TaggingSeconds, AddMultiply: 1, Multiply: 1),
            },
            FiringMode: null,
            BlocksSprint: null,
            AiNoise: 0);
        FirearmDefinition trackerDef = plainStats.Firearm with { Upgrades = [.. plainStats.Firearm.Upgrades, trackerUpgrade] };
        FirearmStats trackerStats = FirearmStats.Of(trackerDef, plainStats.Quality, []);
        FiredShot trackerShot = new(2, plainHit.Shot.Firearm, trackerStats, trackerStats.Damage, plainHit.Shot.Gun);
        BulletHit trackerHit = plainHit with { BulletId = 2, At = 20, Shot = trackerShot };

        Assert.NotNull(shooter.Raid.ApplyPlayerBullet(trackerHit));
        Assert.True(victim.Member.IsTagged(shooter.Raid.WorldSeconds(20)));
        Assert.True(victim.Member.IsTagged(shooter.Raid.WorldSeconds(20) + 4.9));
        Assert.False(victim.Member.IsTagged(shooter.Raid.WorldSeconds(20) + 5.0));
    }

    [Fact]
    public void Observed_life_sends_status_tagged_on_mark_and_removes_on_expiry()
    {
        ScriptedPlayer player = new(loadout: InventoryTests.StandardLoadout());
        ScriptedPlayer watcher = new(player, 43);
        player.Possess();
        watcher.Possess();
        (_, double at) = player.Settle(30, 101);
        (_, at) = watcher.Settle(30, at);
        watcher.Service(at += 0.1);

        if (player.Raid.GameData.Data.GameplayTags.Find(GameNames.TaggedTags.Tagged) is not { } tagged)
        {
            return;
        }

        byte[] added = Delta([], [tagged]);
        byte[] removed = Delta([tagged], []);

        player.Member.MarkTagged(TaggingSeconds, at);
        watcher.Service(at += 0.1);
        Assert.Contains(watcher.Sent, bunch => !bunch.PackageExports && Contains(bunch.Payload, added));

        watcher.Service(at += TaggingSeconds);
        Assert.Contains(watcher.Sent, bunch => !bunch.PackageExports && Contains(bunch.Payload, removed));
    }

    private static byte[] Delta(NetGameplayTag[] removed, NetGameplayTag[] added)
    {
        BitWriter writer = new();
        new GameplayTagCountDelta(removed, added).Write(writer);
        return writer.ToArray();
    }

    private static bool Contains(byte[] haystack, byte[] needle) =>
        haystack.AsSpan().IndexOf(needle) >= 0;
}
