using System.Text.Json;
using Ares.Raid.World.Actors;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.Tests.World;

/// <summary>Tests for placed deployables and grenade traps (<see cref="WorldDeployables"/>).</summary>
public sealed class WorldDeployablesTests
{
    private const long Owner = 1;
    private const long SquadMate = 2;
    private const long Enemy = 3;

    private readonly List<MineVisitor> _visitors = [];
    private readonly List<RaidDeployable> _activations = [];
    private bool _blocked;

    [Fact]
    public void Catalog_contains_all_thirteen_deployables_with_unique_identifiers()
    {
        IReadOnlyList<DeployableSpec> all = DeployableCatalog.All;
        Assert.Equal(13, all.Count);
        Assert.Equal(13, all.Select(spec => spec.Kind).Distinct().Count());
        Assert.Equal(13, all.Select(spec => spec.TechnicalName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(13, all.Select(spec => spec.AssetId).Distinct().Count());

        foreach (DeployableSpec spec in all)
        {
            Assert.Same(spec, DeployableCatalog.Get(spec.Kind));
            Assert.Same(spec, DeployableCatalog.FindByName(spec.TechnicalName));
            Assert.Same(spec, DeployableCatalog.FindByAssetId(spec.AssetId));
        }
    }

    [Fact]
    public void Catalog_matches_real_gamedata_when_available()
    {
        string? dir = Environment.GetEnvironmentVariable("ARES_GAMEDATA_DIR");
        if (string.IsNullOrWhiteSpace(dir))
        {
            return;
        }

        string path = Path.Combine(dir, "usable-items.json");
        if (!File.Exists(path))
        {
            return;
        }

        using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(path));
        Dictionary<string, (int AssetId, string ItemClass, int MaxStack)> real = [];
        foreach (JsonElement element in doc.RootElement.EnumerateArray())
        {
            string name = element.GetProperty("technicalName").GetString() ?? "";
            real[name] = (
                element.GetProperty("assetId").GetInt32(),
                element.GetProperty("itemClass").GetString() ?? "",
                element.GetProperty("maxStack").GetInt32());
        }

        foreach (DeployableSpec spec in DeployableCatalog.All)
        {
            Assert.True(real.TryGetValue(spec.TechnicalName, out (int AssetId, string ItemClass, int MaxStack) entry),
                $"Missing {spec.TechnicalName} in usable-items.json");
            Assert.Equal(entry.AssetId, spec.AssetId);
            Assert.Equal(entry.ItemClass, spec.ItemClass);
            Assert.Equal(entry.MaxStack, spec.MaxStack);
        }
    }

    [Fact]
    public void PlaceAndConsume_takes_one_item_from_inventory_and_rejects_missing_or_empty()
    {
        WorldDeployables deployables = Create();
        DeployableSpec barricade = DeployableCatalog.Get(DeployableKind.Barricade);
        DeployableSpec blocker = DeployableCatalog.Get(DeployableKind.DoorBlocker);
        Guid id = Guid.NewGuid();
        int[] remaining = [1];

        RaidDeployable? placed = deployables.PlaceAndConsume(Consume, id, Shooter(Owner), barricade, default, default, 0);
        Assert.NotNull(placed);
        Assert.Equal(DeployableKind.Barricade, placed.Spec.Kind);
        Assert.Equal(0, remaining[0]);
        Assert.Single(deployables.Live);

        // Second attempt fails because stack is now empty.
        Assert.Null(deployables.PlaceAndConsume(Consume, id, Shooter(Owner), barricade, default, default, 1));
        Assert.Single(deployables.Live);

        // Blocked door does not consume the item.
        remaining[0] = 1;
        Assert.NotNull(deployables.TryBlockDoor(3, Shooter(Owner), default, default, 2));
        Assert.Null(deployables.PlaceAndConsume(Consume, id, Shooter(Owner), blocker, default, default, 3, targetDoorIndex: 3));
        Assert.Equal(1, remaining[0]);
        return;

        bool Consume(Guid item)
        {
            if (item != id || remaining[0] <= 0)
            {
                return false;
            }

            remaining[0]--;
            return true;
        }
    }

    [Theory]
    [InlineData(DeployableKind.BlazeGrenadeTrap)]
    [InlineData(DeployableKind.SmokeGrenadeTrap)]
    [InlineData(DeployableKind.GasGrenadeTrap)]
    [InlineData(DeployableKind.LureGrenadeTrap)]
    public void Grenade_traps_arm_trigger_on_enemy_and_expire_after_duration(DeployableKind kind)
    {
        WorldDeployables deployables = Create();
        DeployableSpec spec = DeployableCatalog.Get(kind);
        RaidDeployable trap = deployables.Place(Shooter(Owner), spec, default, default, 0);

        _visitors.Add(new MineVisitor(Enemy, new Vector3D(150, 0, 50), 30, 80, 0));

        // Before arm delay completes, trap stays standing.
        deployables.Advance(spec.ArmDelay - 0.1);
        Assert.Equal(DeployablePhase.Standing, deployables.All[trap.Index].Phase);
        Assert.Empty(_activations);

        // Once armed, enemy triggers fuse.
        deployables.Advance(spec.ArmDelay);
        Assert.Equal(DeployablePhase.Triggered, deployables.All[trap.Index].Phase);
        Assert.Empty(_activations);

        // After fuse ends, trap activates once.
        double activeAt = spec.ArmDelay + spec.FuseSeconds;
        deployables.Advance(activeAt);
        RaidDeployable active = Assert.Single(_activations);
        Assert.Equal(kind, active.Spec.Kind);
        Assert.Equal(DeployablePhase.Active, deployables.All[trap.Index].Phase);

        // After duration ends, trap is removed.
        deployables.Advance(activeAt + (spec.DurationSeconds ?? 0));
        Assert.Equal(DeployablePhase.Removed, deployables.All[trap.Index].Phase);
        Assert.Empty(deployables.Live);
    }

    [Theory]
    [InlineData(Owner, 100, false, false)]
    [InlineData(SquadMate, 100, false, false)]
    [InlineData(Enemy, 100, true, false)]
    [InlineData(Enemy, 700, false, false)]
    [InlineData(Enemy, 100, false, true)]
    [InlineData(null, 100, false, true)]
    public void Laser_trap_ignores_friends_obstructed_and_out_of_range_visitors(long? player, double distance, bool blocked, bool shouldTrigger)
    {
        WorldDeployables deployables = Create();
        DeployableSpec spec = DeployableCatalog.Get(DeployableKind.GasGrenadeTrap);
        RaidDeployable trap = deployables.Place(Shooter(Owner), spec, default, default, 0);
        _blocked = blocked;
        _visitors.Add(new MineVisitor(player, new Vector3D(distance, 0, 50), 30, 80, 0));

        deployables.Advance(spec.ArmDelay + 0.1);
        Assert.Equal(shouldTrigger, deployables.All[trap.Index].Phase != DeployablePhase.Standing);
    }

    [Fact]
    public void Deadline_counts_down_and_detonates_automatically()
    {
        WorldDeployables deployables = Create();
        DeployableSpec spec = DeployableCatalog.Get(DeployableKind.Deadline);
        RaidDeployable mine = deployables.Place(Shooter(Owner), spec, new Vector3D(10, 20, 30), default, 0);

        deployables.Advance(spec.ArmDelay);
        Assert.Equal(DeployablePhase.Triggered, deployables.All[mine.Index].Phase);

        deployables.Advance(spec.ArmDelay + spec.FuseSeconds - 0.1);
        Assert.Empty(_activations);

        deployables.Advance(spec.ArmDelay + spec.FuseSeconds);
        Assert.Equal(DeployableKind.Deadline, Assert.Single(_activations).Spec.Kind);
        Assert.Equal(DeployablePhase.Removed, deployables.All[mine.Index].Phase);
        Assert.Empty(deployables.Live);
    }

    [Theory]
    [InlineData(DeployableKind.RemoteRaiderFlare)]
    [InlineData(DeployableKind.FireworksBox)]
    public void Remote_traps_trigger_only_for_their_owner(DeployableKind kind)
    {
        WorldDeployables deployables = Create();
        DeployableSpec spec = DeployableCatalog.Get(kind);
        RaidDeployable trap = deployables.Place(Shooter(Owner), spec, default, default, 0);

        Assert.False(deployables.TriggerRemote(trap.Index, Enemy, 2));
        Assert.False(deployables.TriggerRemote(trap.Index, SquadMate, 2));
        Assert.Empty(_activations);

        Assert.True(deployables.TriggerRemote(trap.Index, Owner, 2));
        Assert.Equal(kind, Assert.Single(_activations).Spec.Kind);
        Assert.Equal(DeployablePhase.Active, deployables.All[trap.Index].Phase);
    }

    [Fact]
    public void Surge_coil_pulses_periodically_until_expired()
    {
        WorldDeployables deployables = Create();
        DeployableSpec spec = DeployableCatalog.Get(DeployableKind.SurgeCoil);
        RaidDeployable coil = deployables.Place(Shooter(Owner), spec, default, default, 0);
        _visitors.Add(new MineVisitor(Enemy, new Vector3D(100, 0, 50), 30, 80, 0));

        deployables.Advance(spec.ArmDelay);
        Assert.Single(_activations);

        deployables.Advance(spec.ArmDelay + 2.0);
        Assert.Equal(2, _activations.Count);

        deployables.Advance(spec.ArmDelay + 4.0);
        Assert.Equal(3, _activations.Count);

        deployables.Advance(spec.ArmDelay + (spec.DurationSeconds ?? 0));
        Assert.Equal(DeployablePhase.Removed, deployables.All[coil.Index].Phase);
        Assert.Empty(deployables.Live);
    }

    [Fact]
    public void Door_blocker_prevents_duplicates_and_unblocks_when_destroyed()
    {
        WorldDeployables deployables = Create();
        Assert.False(deployables.IsDoorBlocked(7));

        RaidDeployable? first = deployables.TryBlockDoor(7, Shooter(Owner), default, default, 0);
        Assert.NotNull(first);
        Assert.True(deployables.IsDoorBlocked(7));
        Assert.False(deployables.IsDoorBlocked(8));

        Assert.Null(deployables.TryBlockDoor(7, Shooter(Owner), default, default, 1));

        // Destroying the blocker frees the door.
        Assert.True(deployables.Hit(first.Index, first.Spec.Health, Enemy, 2));
        Assert.Equal(DeployablePhase.Removed, deployables.All[first.Index].Phase);
        Assert.False(deployables.IsDoorBlocked(7));
    }

    [Fact]
    public void Zipline_stores_both_start_and_end_anchors()
    {
        WorldDeployables deployables = Create();
        Vector3D start = new(100, 200, 300);
        Vector3D end = new(900, 200, 600);
        RaidDeployable zip = deployables.Place(Shooter(Owner), DeployableCatalog.Get(DeployableKind.Zipline), start, default, 0, endLocation: end);

        Assert.Equal(start, zip.Location);
        Assert.Equal(end, zip.EndLocation);
        Assert.Equal(DeployablePhase.Standing, zip.Phase);
    }

    [Fact]
    public void Disarming_a_trap_prevents_triggering_and_lets_damage_remove_it_silently()
    {
        WorldDeployables deployables = Create();
        DeployableSpec spec = DeployableCatalog.Get(DeployableKind.Noisemaker);
        RaidDeployable trap = deployables.Place(Shooter(Owner), spec, default, default, 0);

        Assert.True(deployables.Disarm(trap.Index, 0.5));
        Assert.False(deployables.Disarm(trap.Index, 0.6));

        _visitors.Add(new MineVisitor(Enemy, new Vector3D(50, 0, 50), 30, 80, 0));
        deployables.Advance(10);
        Assert.Equal(DeployablePhase.Disarmed, deployables.All[trap.Index].Phase);
        Assert.Empty(_activations);

        Assert.True(deployables.Hit(trap.Index, spec.Health, Enemy, 11));
        Assert.Equal(DeployablePhase.Removed, deployables.All[trap.Index].Phase);
        Assert.Empty(_activations);
    }

    [Fact]
    public void Armed_trap_triggers_when_broken_by_enemy_but_ignores_squad_friendly_fire()
    {
        WorldDeployables deployables = Create();
        DeployableSpec spec = DeployableCatalog.Get(DeployableKind.SmokeGrenadeTrap);
        RaidDeployable trap = deployables.Place(Shooter(Owner), spec, default, default, 0);

        Assert.False(deployables.Hit(trap.Index, 100, SquadMate, 0.1));
        Assert.Equal(DeployablePhase.Standing, deployables.All[trap.Index].Phase);

        Assert.True(deployables.Hit(trap.Index, 100, Enemy, 0.2));
        Assert.Equal(DeployablePhase.Active, deployables.All[trap.Index].Phase);
        Assert.Single(_activations);
    }

    [Fact]
    public void Evicts_oldest_disarmed_before_standing_when_max_live_reached()
    {
        WorldDeployables deployables = Create(maxLive: 2);
        RaidDeployable first = deployables.Place(Shooter(Owner), DeployableCatalog.Get(DeployableKind.Barricade), default, default, 0);
        RaidDeployable second = deployables.Place(Shooter(Owner), DeployableCatalog.Get(DeployableKind.Noisemaker), default, default, 1);
        Assert.True(deployables.Disarm(second.Index, 2));

        RaidDeployable third = deployables.Place(Shooter(Owner), DeployableCatalog.Get(DeployableKind.WhiteFlag), default, default, 3);
        Assert.Equal(DeployablePhase.Standing, deployables.All[first.Index].Phase);
        Assert.Equal(DeployablePhase.Removed, deployables.All[second.Index].Phase);
        Assert.Equal(DeployablePhase.Standing, deployables.All[third.Index].Phase);
    }

    private WorldDeployables Create(int maxLive = 64) =>
        new(() => _visitors, (a, b) => a == b || (a is Owner or SquadMate && b is Owner or SquadMate), (_, _) => !_blocked, _activations.Add, maxLive);

    private static RoundShooter Shooter(long id) => new(id, (uint)id, (ulong)id, default, false);
}
