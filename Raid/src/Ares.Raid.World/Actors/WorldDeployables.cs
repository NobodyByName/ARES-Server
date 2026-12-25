using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Inventory;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Actors;

/// <summary>The kind of quick-use deployable or grenade trap a raider puts down.</summary>
public enum DeployableKind
{
    /// <summary>Deployable cover barricade (<c>DA_Item_DeployableBarricade</c>).</summary>
    Barricade,

    /// <summary>Device that blocks a door until destroyed or removed (<c>DA_Item_DoorBlocker</c>).</summary>
    DoorBlocker,

    /// <summary>Two-anchor zipline placed between two points (<c>DA_Item_Zipline</c>).</summary>
    Zipline,

    /// <summary>Laser-triggered incendiary grenade trap (<c>DA_Item_LaserTrap_DoTGrenade</c>).</summary>
    BlazeGrenadeTrap,

    /// <summary>Laser-triggered smoke grenade trap (<c>DA_Item_LaserTrap_SmokeGrenade</c>).</summary>
    SmokeGrenadeTrap,

    /// <summary>Laser-triggered stamina-drain gas grenade trap (<c>DA_Item_LaserTrap_StaminaDoT</c>).</summary>
    GasGrenadeTrap,

    /// <summary>Laser-triggered decoy/lure grenade trap (<c>DA_Item_LaserTrap_ThrowableDecoy</c>).</summary>
    LureGrenadeTrap,

    /// <summary>High-damage timed explosive mine (<c>DA_Item_TimedMine_Explosive</c>).</summary>
    Deadline,

    /// <summary>Remote-triggered raider flare trap (<c>DA_Item_Deployable_RemoteFlareTrap</c>).</summary>
    RemoteRaiderFlare,

    /// <summary>Proximity sound-emitter trap (<c>DA_Item_Deployable_SoundTrap</c>).</summary>
    Noisemaker,

    /// <summary>Periodic electric emitter trap (<c>DA_Item_EmitterTrap_TeslaCoil</c>).</summary>
    SurgeCoil,

    /// <summary>Remote-triggered fireworks box (<c>DA_Item_RemoteTrap_FireworkBox</c>).</summary>
    FireworksBox,

    /// <summary>Deployable white flag marker (<c>DA_Item_WhiteFlag</c>).</summary>
    WhiteFlag,
}

/// <summary>What a placed deployable or trap does now.</summary>
public enum DeployablePhase
{
    /// <summary>It stands where it was placed; traps watch for visitors once armed.</summary>
    Standing,

    /// <summary>It was set off (by proximity, remote trigger, damage, or timer) and counts down its fuse.</summary>
    Triggered,

    /// <summary>Its effect is running (cloud, fire, lure, emitter pulse, noise, flare, or fireworks).</summary>
    Active,

    /// <summary>Somebody disarmed it: it stands inert until broken or removed.</summary>
    Disarmed,

    /// <summary>It is gone: expired, destroyed, picked up, or evicted for a newer one.</summary>
    Removed,
}

/// <summary>Parameters of a deployable item or grenade trap.</summary>
/// <param name="Kind">Which deployable it is.</param>
/// <param name="TechnicalName">The item's technical name in game data.</param>
/// <param name="AssetId">The item's asset id from <c>usable-items.json</c>.</param>
/// <param name="ItemClass">The item blueprint class path.</param>
/// <param name="ArmDelay">Seconds after placement before a trap watches for visitors or starts pulsing.</param>
/// <param name="TriggerRadius">Proximity trigger or emitter radius in centimetres; 0 if not proximity-triggered.</param>
/// <param name="FuseSeconds">Seconds from trigger (or arming for timed mines) until activation.</param>
/// <param name="DurationSeconds">Seconds the active effect persists before removal; null for persistent structures.</param>
/// <param name="Health">Damage the deployable absorbs before breaking (or triggering if an armed trap).</param>
/// <param name="IsTrap">Whether it is a trap that can be triggered and disarmed.</param>
/// <param name="IsRemoteTriggered">Whether the owner can trigger it remotely.</param>
/// <param name="BlocksDoor">Whether it attaches to and blocks a door.</param>
/// <param name="PulseIntervalSeconds">Seconds between periodic pulses while active; null if it triggers once.</param>
/// <param name="MaxStack">Maximum stack size in inventory from <c>usable-items.json</c>.</param>
public sealed record DeployableSpec(
    DeployableKind Kind,
    string TechnicalName,
    int AssetId,
    string ItemClass,
    double ArmDelay,
    double TriggerRadius,
    double FuseSeconds,
    double? DurationSeconds,
    double Health,
    bool IsTrap,
    bool IsRemoteTriggered = false,
    bool BlocksDoor = false,
    double? PulseIntervalSeconds = null,
    int MaxStack = 3);

/// <summary>
/// The server-side specs for the 13 <c>Inventory.ItemType.Deployable</c> items not already handled by
/// <see cref="WorldMines"/> or <see cref="WorldBeacons"/>. Asset IDs, technical names, item classes, and
/// stack sizes match <c>usable-items.json</c>; trigger/timing/health values are server defaults until live
/// captures pin down exact Blueprint values.
/// </summary>
public static class DeployableCatalog
{
    private static readonly DeployableSpec[] s_all =
    [
        new(
            DeployableKind.Barricade,
            "DA_Item_DeployableBarricade",
            1671732587,
            "/Game/Pioneer/Items/Deployables/DeployableBarricade/BP_Item_DeployableBarricade.BP_Item_DeployableBarricade_C",
            ArmDelay: 0,
            TriggerRadius: 0,
            FuseSeconds: 0,
            DurationSeconds: null,
            Health: 250,
            IsTrap: false),
        new(
            DeployableKind.DoorBlocker,
            "DA_Item_DoorBlocker",
            -699310837,
            "/Game/Pioneer/Items/Deployables/DoorBlocker/BP_Item_DoorBlocker.BP_Item_DoorBlocker_C",
            ArmDelay: 0,
            TriggerRadius: 0,
            FuseSeconds: 0,
            DurationSeconds: null,
            Health: 150,
            IsTrap: false,
            BlocksDoor: true),
        new(
            DeployableKind.Zipline,
            "DA_Item_Zipline",
            793992947,
            "/Game/Pioneer/Items/Deployables/Zipline/BP_Item_Zipline.BP_Item_Zipline_C",
            ArmDelay: 0,
            TriggerRadius: 0,
            FuseSeconds: 0,
            DurationSeconds: null,
            Health: 100,
            IsTrap: false),
        new(
            DeployableKind.BlazeGrenadeTrap,
            "DA_Item_LaserTrap_DoTGrenade",
            -1996442482,
            "/Game/Pioneer/Items/Deployables/LaserTrap_DoTGrenade/BP_Item_LaserTrap_DoTGrenade.BP_Item_LaserTrap_DoTGrenade_C",
            ArmDelay: 1.5,
            TriggerRadius: 400,
            FuseSeconds: 0.25,
            DurationSeconds: 10,
            Health: 10,
            IsTrap: true),
        new(
            DeployableKind.SmokeGrenadeTrap,
            "DA_Item_LaserTrap_SmokeGrenade",
            1117674957,
            "/Game/Pioneer/Items/Deployables/LaserTrap_SmokeGrenade/BP_Item_LaserTrap_SmokeGrenade.BP_Item_LaserTrap_SmokeGrenade_C",
            ArmDelay: 1.5,
            TriggerRadius: 400,
            FuseSeconds: 0.25,
            DurationSeconds: 15,
            Health: 10,
            IsTrap: true),
        new(
            DeployableKind.GasGrenadeTrap,
            "DA_Item_LaserTrap_StaminaDoT",
            -871523219,
            "/Game/Pioneer/Items/Deployables/LaserTrap_StaminaDoT/BP_Item_LaserTrap_StaminaDoT.BP_Item_LaserTrap_StaminaDoT_C",
            ArmDelay: 1.5,
            TriggerRadius: 400,
            FuseSeconds: 0.25,
            DurationSeconds: 12,
            Health: 10,
            IsTrap: true),
        new(
            DeployableKind.LureGrenadeTrap,
            "DA_Item_LaserTrap_ThrowableDecoy",
            305351814,
            "/Game/Pioneer/Items/Deployables/LaserTrap_ThrowableDecoy/BP_Item_LaserTrap_ThrowableDecoy.BP_Item_LaserTrap_ThrowableDecoy_C",
            ArmDelay: 1.5,
            TriggerRadius: 450,
            FuseSeconds: 0.2,
            DurationSeconds: 12,
            Health: 10,
            IsTrap: true),
        new(
            DeployableKind.Deadline,
            "DA_Item_TimedMine_Explosive",
            409593267,
            "/Game/Pioneer/Items/Deployables/TimedMine_Explosive/BP_Item_TimedMine_Explosive.BP_Item_TimedMine_Explosive_C",
            ArmDelay: 0.5,
            TriggerRadius: 0,
            FuseSeconds: 6,
            DurationSeconds: 0,
            Health: 50,
            IsTrap: true,
            MaxStack: 1),
        new(
            DeployableKind.RemoteRaiderFlare,
            "DA_Item_Deployable_RemoteFlareTrap",
            1117029558,
            "/Game/Pioneer/Items/Deployables/RemoteFlareTrap/BP_Item_Deployable_RemoteFlareTrap.BP_Item_Deployable_RemoteFlareTrap_C",
            ArmDelay: 1,
            TriggerRadius: 0,
            FuseSeconds: 0,
            DurationSeconds: 15,
            Health: 15,
            IsTrap: true,
            IsRemoteTriggered: true),
        new(
            DeployableKind.Noisemaker,
            "DA_Item_Deployable_SoundTrap",
            2028871781,
            "/Game/Pioneer/Items/Deployables/SoundTrap/BP_Item_Deployable_SoundTrap.BP_Item_Deployable_SoundTrap_C",
            ArmDelay: 1,
            TriggerRadius: 600,
            FuseSeconds: 0,
            DurationSeconds: 8,
            Health: 15,
            IsTrap: true),
        new(
            DeployableKind.SurgeCoil,
            "DA_Item_EmitterTrap_TeslaCoil",
            -828273506,
            "/Game/Pioneer/Items/Deployables/EmitterTrap_TeslaCoil_01/BP_Item_EmitterTrap_TeslaCoil.BP_Item_EmitterTrap_TeslaCoil_C",
            ArmDelay: 1.5,
            TriggerRadius: 500,
            FuseSeconds: 0,
            DurationSeconds: 20,
            Health: 40,
            IsTrap: true,
            PulseIntervalSeconds: 2),
        new(
            DeployableKind.FireworksBox,
            "DA_Item_RemoteTrap_FireworkBox",
            -1616698820,
            "/Game/Pioneer/Items/Deployables/RemoteTrap_FireworkBox/BP_Item_RemoteTrap_FireworkBox.BP_Item_RemoteTrap_FireworkBox_C",
            ArmDelay: 1,
            TriggerRadius: 0,
            FuseSeconds: 0,
            DurationSeconds: 10,
            Health: 20,
            IsTrap: true,
            IsRemoteTriggered: true,
            MaxStack: 1),
        new(
            DeployableKind.WhiteFlag,
            "DA_Item_WhiteFlag",
            -1708115302,
            "/Game/Pioneer/Items/Deployables/WhiteFlag/BP_Item_WhiteFlag.BP_Item_WhiteFlag_C",
            ArmDelay: 0,
            TriggerRadius: 0,
            FuseSeconds: 0,
            DurationSeconds: null,
            Health: 20,
            IsTrap: false,
            MaxStack: 5),
    ];

    private static readonly Dictionary<DeployableKind, DeployableSpec> s_byKind = s_all.ToDictionary(spec => spec.Kind);
    private static readonly Dictionary<string, DeployableSpec> s_byName = s_all.ToDictionary(spec => spec.TechnicalName, StringComparer.Ordinal);
    private static readonly Dictionary<int, DeployableSpec> s_byAssetId = s_all.ToDictionary(spec => spec.AssetId);

    /// <summary>All deployable and trap specs in the catalog.</summary>
    public static IReadOnlyList<DeployableSpec> All => s_all;

    /// <summary>Gets the spec for a deployable kind.</summary>
    public static DeployableSpec Get(DeployableKind kind) => s_byKind[kind];

    /// <summary>Looks up a spec by its technical name.</summary>
    public static DeployableSpec? FindByName(string technicalName) => s_byName.GetValueOrDefault(technicalName);

    /// <summary>Looks up a spec by its asset id.</summary>
    public static DeployableSpec? FindByAssetId(int assetId) => s_byAssetId.GetValueOrDefault(assetId);
}

/// <summary>A placed deployable or grenade trap in the raid.</summary>
/// <param name="Index">Its index among the raid's deployables.</param>
/// <param name="Spec">Its parameters.</param>
/// <param name="Owner">Who placed it, as they were then.</param>
/// <param name="Location">Where it stands, in world centimetres.</param>
/// <param name="Rotation">How it is oriented.</param>
/// <param name="PlacedAt">Raid world time it was placed.</param>
/// <param name="Health">Remaining health before breaking (or triggering if an armed trap).</param>
public sealed record RaidDeployable(
    int Index,
    DeployableSpec Spec,
    RoundShooter Owner,
    Vector3D Location,
    Rotator Rotation,
    double PlacedAt,
    double Health)
{
    /// <summary>What it does now.</summary>
    public DeployablePhase Phase { get; init; } = DeployablePhase.Standing;

    /// <summary>Raid world time its current phase began.</summary>
    public double Since { get; init; } = PlacedAt;

    /// <summary>For a <see cref="DeployableKind.DoorBlocker"/>, the index of the blocked door.</summary>
    public int? TargetDoorIndex { get; init; }

    /// <summary>For a <see cref="DeployableKind.Zipline"/>, the far anchor position in world centimetres.</summary>
    public Vector3D? EndLocation { get; init; }

    /// <summary>Number of pulses fired by a periodic emitter while active.</summary>
    public int PulsesFired { get; init; }

    /// <summary>Whether it is still standing in the world.</summary>
    public bool Stands => Phase is DeployablePhase.Standing or DeployablePhase.Disarmed;

    /// <summary>Whether it has been removed.</summary>
    public bool Gone => Phase == DeployablePhase.Removed;
}

/// <summary>
/// Tracks placed deployables and grenade traps in a raid: cover barricades, door blockers, ziplines,
/// laser grenade traps (blaze, smoke, gas, lure), Deadline timed mine, noisemaker, surge coil,
/// remote raider flare, fireworks box, and white flag. Used on the game loop only.
/// </summary>
/// <remarks>
/// Client actor spawn/FX bunches for these classes are not yet captured in live traces; replication is
/// deferred until captures exist, while server-side placement, consumption, triggering, damage, disarming,
/// door blocking, and effect callbacks run through this store.
/// </remarks>
/// <param name="visitors">Living raiders and ARCs in the raid.</param>
/// <param name="friends">Whether two raiders are the same or in the same squad.</param>
/// <param name="sees">Whether nothing obstructs line of sight between two points.</param>
/// <param name="activated">Called when a trap or emitter activates (or pulses).</param>
/// <param name="maxLive">Maximum number of live deployables before the oldest is evicted.</param>
public sealed class WorldDeployables(
    Func<IReadOnlyList<MineVisitor>> visitors,
    Func<long, long, bool> friends,
    Func<Vector3D, Vector3D, bool> sees,
    Action<RaidDeployable> activated,
    int maxLive = 64)
{
    private const double Tolerance = 1e-6;

    private readonly Func<IReadOnlyList<MineVisitor>> _visitors = visitors ?? throw new ArgumentNullException(nameof(visitors));
    private readonly Func<long, long, bool> _friends = friends ?? throw new ArgumentNullException(nameof(friends));
    private readonly Func<Vector3D, Vector3D, bool> _sees = sees ?? throw new ArgumentNullException(nameof(sees));
    private readonly Action<RaidDeployable> _activated = activated ?? throw new ArgumentNullException(nameof(activated));
    private readonly List<RaidDeployable> _items = [];
    private readonly List<int> _live = [];

    /// <summary>Every deployable ever placed in the raid, indexed by <see cref="RaidDeployable.Index"/>.</summary>
    public IReadOnlyList<RaidDeployable> All => _items;

    /// <summary>Indices of deployables that are not yet removed, oldest first.</summary>
    public IReadOnlyList<int> Live => _live;

    /// <summary>Places a deployable or trap in the raid.</summary>
    public RaidDeployable Place(
        RoundShooter owner,
        DeployableSpec spec,
        Vector3D location,
        Rotator rotation,
        double world,
        int? targetDoorIndex = null,
        Vector3D? endLocation = null)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(spec);
        if (_live.Count >= maxLive && (Oldest(DeployablePhase.Disarmed) ?? Oldest(DeployablePhase.Standing) ?? OldestAny()) is { } oldest)
        {
            Remove(oldest.Index, world);
        }

        RaidDeployable deployable = new(_items.Count, spec, owner, location, rotation, world, spec.Health)
        {
            TargetDoorIndex = targetDoorIndex,
            EndLocation = endLocation,
        };
        _items.Add(deployable);
        _live.Add(deployable.Index);
        return deployable;
    }

    /// <summary>Consumes one unit from the player's inventory stack and places the deployable if successful.</summary>
    /// <returns>The placed deployable, or null if the stack did not have an item to consume.</returns>
    public RaidDeployable? PlaceAndConsume(
        RaidInventory inventory,
        Guid itemId,
        RoundShooter owner,
        DeployableSpec spec,
        Vector3D location,
        Rotator rotation,
        double world,
        int? targetDoorIndex = null,
        Vector3D? endLocation = null)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        return PlaceAndConsume(id => inventory.TakeFrom(id, 1), itemId, owner, spec, location, rotation, world, targetDoorIndex, endLocation);
    }

    /// <summary>Consumes one unit using <paramref name="consume"/> and places the deployable if successful.</summary>
    /// <returns>The placed deployable, or null if the item could not be consumed or the target door is already blocked.</returns>
    public RaidDeployable? PlaceAndConsume(
        Func<Guid, bool> consume,
        Guid itemId,
        RoundShooter owner,
        DeployableSpec spec,
        Vector3D location,
        Rotator rotation,
        double world,
        int? targetDoorIndex = null,
        Vector3D? endLocation = null)
    {
        ArgumentNullException.ThrowIfNull(consume);
        ArgumentNullException.ThrowIfNull(spec);
        if (spec.BlocksDoor && targetDoorIndex is { } door && IsDoorBlocked(door))
        {
            return null;
        }

        return consume(itemId)
            ? Place(owner, spec, location, rotation, world, targetDoorIndex, endLocation)
            : null;
    }

    /// <summary>Attaches a <see cref="DeployableKind.DoorBlocker"/> to a door if it is not already blocked.</summary>
    /// <returns>The blocker, or null if the door is already blocked.</returns>
    public RaidDeployable? TryBlockDoor(int doorIndex, RoundShooter owner, Vector3D location, Rotator rotation, double world) =>
        IsDoorBlocked(doorIndex)
            ? null
            : Place(owner, DeployableCatalog.Get(DeployableKind.DoorBlocker), location, rotation, world, targetDoorIndex: doorIndex);

    /// <summary>Whether any live <see cref="DeployableKind.DoorBlocker"/> currently blocks the specified door.</summary>
    public bool IsDoorBlocked(int doorIndex) =>
        _live.Any(index => _items[index] is { Spec.BlocksDoor: true, TargetDoorIndex: var door } && door == doorIndex);

    /// <summary>Advances trap arming, proximity checks, timed fuses, periodic pulses, and expiry up to <paramref name="world"/>.</summary>
    public void Advance(double world)
    {
        if (_live.Count == 0)
        {
            return;
        }

        bool needsVisitors = _live.Any(index => WatchesProximity(_items[index], world));
        IReadOnlyList<MineVisitor> near = needsVisitors ? _visitors() : [];
        foreach (int index in _live.ToArray())
        {
            RaidDeployable item = _items[index];
            switch (item.Phase)
            {
                case DeployablePhase.Standing:
                    AdvanceStanding(item, near, world);
                    break;
                case DeployablePhase.Triggered:
                    if (world + Tolerance >= item.Since + item.Spec.FuseSeconds)
                    {
                        Activate(item, world);
                    }

                    break;
                case DeployablePhase.Active:
                    AdvanceActive(item, world);
                    break;
            }
        }
    }

    /// <summary>Remotely triggers a trap owned by <paramref name="by"/> (such as Remote Raider Flare or Fireworks Box).</summary>
    public bool TriggerRemote(int index, long by, double world)
    {
        if (index < 0 || index >= _items.Count)
        {
            return false;
        }

        RaidDeployable item = _items[index];
        if (!item.Spec.IsRemoteTriggered || item.Phase != DeployablePhase.Standing || item.Owner.Id != by)
        {
            return false;
        }

        BeginTrigger(item, world);
        return true;
    }

    /// <summary>Applies damage to a standing deployable. Armed traps trigger when broken; others and disarmed traps are removed.</summary>
    public bool Hit(int index, double damage, long by, double world)
    {
        if (index < 0 || index >= _items.Count)
        {
            return false;
        }

        RaidDeployable item = _items[index];
        if (!item.Stands || damage <= 0)
        {
            return false;
        }

        if (item.Spec.IsTrap && by != item.Owner.Id && _friends(item.Owner.Id, by))
        {
            return false;
        }

        RaidDeployable hurt = item with { Health = Math.Max(0, item.Health - damage) };
        _items[index] = hurt;
        if (hurt.Health > 0)
        {
            return true;
        }

        if (hurt.Spec.IsTrap && hurt.Phase == DeployablePhase.Standing)
        {
            Activate(hurt, world);
        }
        else
        {
            Remove(index, world);
        }

        return true;
    }

    /// <summary>Disarms a standing trap so it can no longer trigger.</summary>
    public bool Disarm(int index, double world)
    {
        if (index < 0 || index >= _items.Count)
        {
            return false;
        }

        RaidDeployable item = _items[index];
        if (!item.Spec.IsTrap || item.Phase != DeployablePhase.Standing)
        {
            return false;
        }

        _items[index] = item with { Phase = DeployablePhase.Disarmed, Since = world };
        return true;
    }

    /// <summary>Removes a deployable from the live set.</summary>
    public bool Remove(int index, double world)
    {
        if (index < 0 || index >= _items.Count)
        {
            return false;
        }

        RaidDeployable item = _items[index];
        if (item.Gone)
        {
            return false;
        }

        _items[index] = item with { Phase = DeployablePhase.Removed, Since = world };
        _live.Remove(index);
        return true;
    }

    private void AdvanceStanding(RaidDeployable item, IReadOnlyList<MineVisitor> near, double world)
    {
        if (!Armed(item, world))
        {
            return;
        }

        if (item.Spec.Kind == DeployableKind.Deadline)
        {
            BeginTrigger(item, world);
        }
        else if (item.Spec.TriggerRadius > 0 && near.Any(visitor => Notices(item, visitor)))
        {
            BeginTrigger(item, world);
        }
    }

    private void AdvanceActive(RaidDeployable item, double world)
    {
        if (item.Spec.PulseIntervalSeconds is { } interval && interval > 0)
        {
            int due = (int)Math.Floor(((world - item.Since) / interval) + Tolerance) + 1;
            if (due > item.PulsesFired && (item.Spec.DurationSeconds is not { } maxDuration || world < item.Since + maxDuration))
            {
                RaidDeployable pulsed = item with { PulsesFired = due };
                _items[item.Index] = pulsed;
                _activated(pulsed);
            }
        }

        if (item.Spec.DurationSeconds is { } duration && world + Tolerance >= item.Since + duration)
        {
            Remove(item.Index, world);
        }
    }

    private void BeginTrigger(RaidDeployable item, double world)
    {
        if (item.Spec.FuseSeconds <= 0)
        {
            Activate(item, world);
            return;
        }

        _items[item.Index] = item with { Phase = DeployablePhase.Triggered, Since = world };
    }

    private void Activate(RaidDeployable item, double world)
    {
        RaidDeployable active = item with
        {
            Phase = DeployablePhase.Active,
            Since = world,
            PulsesFired = 1,
        };
        _items[item.Index] = active;
        _activated(active);

        if (active.Spec.DurationSeconds is <= 0)
        {
            Remove(active.Index, world);
        }
    }

    private static bool Armed(RaidDeployable item, double world) =>
        item.Spec.IsTrap && item.Phase == DeployablePhase.Standing && world + Tolerance >= item.PlacedAt + item.Spec.ArmDelay;

    private static bool WatchesProximity(RaidDeployable item, double world) =>
        item.Spec.TriggerRadius > 0 && Armed(item, world);

    private bool Notices(RaidDeployable item, MineVisitor visitor) =>
        Distance(item.Location, visitor) <= item.Spec.TriggerRadius
        && !(visitor.Player is { } player && _friends(item.Owner.Id, player))
        && _sees(item.Location, visitor.Centre);

    private RaidDeployable? Oldest(DeployablePhase phase) => _live.Select(index => _items[index]).FirstOrDefault(item => item.Phase == phase);

    private RaidDeployable? OldestAny() => _live.Count > 0 ? _items[_live[0]] : null;

    private static double Distance(Vector3D from, MineVisitor visitor)
    {
        double half = Math.Max(visitor.HalfHeight - visitor.Radius, 0);
        Vector3D nearest = visitor.Centre with { Z = Math.Clamp(from.Z, visitor.Centre.Z - half, visitor.Centre.Z + half) };
        return Math.Max(ArcRoutes.Distance(from, nearest) - visitor.Radius, 0);
    }
}
