using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.Game.Inventory;
using Ares.Common.Game.Players;
using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Movement;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>Why an operator command could not act on the player.</summary>
public enum AdminRefusal
{
    /// <summary>The command acted.</summary>
    None,

    /// <summary>The character is not possessed yet.</summary>
    NotPossessed,

    /// <summary>The player has extracted (an elevator left with them, or an operator extracted them).</summary>
    Departed,

    /// <summary>An earlier teleport has not reached the client yet.</summary>
    TeleportPending,

    /// <summary>The character is in a server-run interaction (a breach, search, open container or elevator hold).</summary>
    Busy,

    /// <summary>The destination is outside the range a frame can carry.</summary>
    OutOfRange,

    /// <summary>No container has that index.</summary>
    NoSuchContainer,

    /// <summary>The raid has no ids left for another container.</summary>
    NoContainerIds,

    /// <summary>The raid spawned as many ARCs as it can.</summary>
    NoArcIds,

    /// <summary>The map has no ARC spawner with that id.</summary>
    NoSuchSpawner,

    /// <summary>The spawner's enemy table does not hold the ARC.</summary>
    SpawnerLacksArc,

    /// <summary>The raid has no ARC with that number, or it was despawned.</summary>
    NoSuchArc,

    /// <summary>The ARC is dead or takes no damage, has no such part, or the part is broken already.</summary>
    ArcUndamaged,

    /// <summary>The ARC is a wreck.</summary>
    ArcWrecked,

    /// <summary>The ARC cannot fire: it is dead or a wreck, has no weapon, or is firing already.</summary>
    ArcCannotFire,

    /// <summary>No item has that technical name.</summary>
    NoSuchItem,

    /// <summary>The item cannot be carried in a raid (a currency, cosmetic or item with child slots).</summary>
    ItemNotCarried,

    /// <summary>The quantity is not between 1 and the item's stack size.</summary>
    InvalidQuantity,

    /// <summary>Every pickup channel of the player's client is in use right now.</summary>
    NoPickupChannels,

    /// <summary>The character is not up: it is downed or dead already.</summary>
    NotAlive,

    /// <summary>The character is dead already.</summary>
    Dead,

    /// <summary>The character is not downed.</summary>
    NotDowned,
}

/// <summary>An item stack an operator spawned in front of a player.</summary>
/// <param name="Pickup">The pickup holding it.</param>
/// <param name="OnGround">Whether it lies on the ground found below; otherwise it floats just above the character's feet.</param>
public sealed record SpawnedItem(WorldPickup Pickup, bool OnGround);

/// <summary>
/// Operator commands acting on this player: moving the character and spawning containers and ARCs next to it. A teleport is a
/// pawn frame at the client's latest input frame that puts the character at rest at the destination; the client
/// takes every pawn frame as its character's state, rolls its prediction back to that frame and continues from
/// there. Until the client's reports come from the destination, no other frame goes out, so none moves it back.
/// </summary>
public sealed partial class PlayerChannels
{
    // How far past its prompt's depth, on a container's front, a teleport to it puts the character, and the height
    // above the container's base it starts from (it then settles on the floor).
    private const double LootTeleportDistance = 90;
    private const double LootTeleportLift = 50;

    // How far in front of the character a spawned container stands.
    private const double SpawnedLootDistance = 200;

    // How far in front of the character a spawned ARC hovers, and its height above the character's feet: about head
    // height, the top of the character's capsule.
    private const double SpawnedArcDistance = 350;
    private double SpawnedArcHeight => 2 * _raid.GameData.Map.PlayerStartCapsule.HalfHeight;

    // A large ARC goes this many of its body radii away, and half as many up, so that it touches neither the player nor the ground.
    private const double SpawnedArcBodies = 3;

    // How far in front of the character a spawned item lies, and how high above the ground below (or, with no ground
    // there, above the character's feet). The ground is looked for from the capsule centre's height down to this many
    // capsule half heights.
    private const double SpawnedItemDistance = 150;
    private const double SpawnedItemLift = 10;
    private const double SpawnedItemGroundProbe = 4;

    // Seconds a teleport waits for the client's reports to come from its destination; then frames resume anyway.
    private const double TeleportConfirmSeconds = 3;

    private PendingTeleport? _teleport;

    /// <summary>The player's user id.</summary>
    public long UserId => _member.Id;

    /// <summary>The player's in-game name from the party profiles, or null when the party sent none.</summary>
    public string? DisplayName => _member.Profiles.FirstOrDefault(profile => profile.TenancyUserId.Value == (ulong)_member.Id)?.DisplayName;

    /// <summary>Where the character stands (at its feet): a pending teleport's destination, else the latest reported position.</summary>
    public Vector3D? CharacterPosition => _teleport?.Position ?? InputPosition;

    /// <summary>The character's heading in radians: a pending teleport's, else the latest reported one.</summary>
    public double? CharacterYaw => _teleport?.Yaw ?? InputYaw;

    /// <summary>Whether a teleport waits for the client's reports to come from its destination.</summary>
    public bool TeleportPending => _teleport is not null;

    /// <summary>Teleport frames sent.</summary>
    public int Teleports { get; private set; }

    /// <summary>The raid's loot containers, including those spawned during the raid.</summary>
    public IReadOnlyList<LootContainer> LootContainers => _raid.Loot.Containers;

    /// <summary>Moves the character to a place, at rest.</summary>
    /// <param name="position">Destination at the character's feet, in world units.</param>
    /// <param name="yaw">Heading in radians, or null to keep the current one.</param>
    /// <returns>Why it could not, or <see cref="AdminRefusal.None"/>.</returns>
    public AdminRefusal Teleport(Vector3D position, double? yaw = null)
    {
        if (Phase != DeliveryPhase.Possessed)
        {
            return AdminRefusal.NotPossessed;
        }

        if (_departure.Departed)
        {
            return AdminRefusal.Departed;
        }

        if (_teleport is not null)
        {
            return AdminRefusal.TeleportPending;
        }

        if (_frames.InteractionFramesHeld(this, _raid.Clock()) || _loot.ContainerOpen)
        {
            return AdminRefusal.Busy;
        }

        if (!(Math.Abs(position.X) < PawnBlackboard.PositionRange && Math.Abs(position.Y) < PawnBlackboard.PositionRange
            && Math.Abs(position.Z) < PawnBlackboard.PositionRange) || yaw is { } heading && !double.IsFinite(heading))
        {
            return AdminRefusal.OutOfRange;
        }

        Vector3D from = InputPosition ?? _member.Spawn.Location;
        _teleport = new PendingTeleport(position, yaw ?? InputYaw ?? (_member.Spawn.Yaw * Math.PI / 180), from);
        return AdminRefusal.None;
    }

    /// <summary>Moves the character in front of a container, facing its prompt.</summary>
    /// <param name="index">Index in <see cref="LootContainers"/>.</param>
    /// <returns>Why it could not, or <see cref="AdminRefusal.None"/>.</returns>
    public AdminRefusal TeleportToLoot(int index)
    {
        if (index < 0 || index >= _raid.Loot.Containers.Count)
        {
            return AdminRefusal.NoSuchContainer;
        }

        LootContainer container = _raid.Loot.Containers[index];
        // Stand on the container's front (its +X; the prompt is often on a side), past the prompt's depth, facing the
        // prompt so it stays within reach. Only the yaw turns it: with its pitch, a tilted container (a machine door)
        // aims the teleport into geometry.
        double depth = Math.Max(container.Class.PromptLocation.X, 0) + LootTeleportDistance;
        Vector3D front = new Rotator(0, container.Rotation.Yaw, 0).Rotate(new Vector3D(depth, 0, 0));
        Vector3D destination = new(container.Location.X + front.X, container.Location.Y + front.Y, container.Location.Z + LootTeleportLift);
        Vector3D prompt = container.Prompt;
        return Teleport(destination, Math.Atan2(prompt.Y - destination.Y, prompt.X - destination.X));
    }

    /// <summary>Spawns a container in front of the character, its prompt turned towards it.</summary>
    /// <param name="type">The container's class.</param>
    /// <param name="container">The spawned container.</param>
    /// <returns>Why it could not, or <see cref="AdminRefusal.None"/>.</returns>
    public AdminRefusal SpawnLoot(LootContainerClass type, out LootContainer? container)
    {
        ArgumentNullException.ThrowIfNull(type);
        container = null;
        if (Phase != DeliveryPhase.Possessed)
        {
            return AdminRefusal.NotPossessed;
        }

        Vector3D feet = CharacterPosition ?? _member.Spawn.Location;
        double yaw = CharacterYaw ?? (_member.Spawn.Yaw * Math.PI / 180);
        Vector3D location = new(Math.Round(feet.X + (SpawnedLootDistance * Math.Cos(yaw))), Math.Round(feet.Y + (SpawnedLootDistance * Math.Sin(yaw))),
            Math.Round(feet.Z));

        // The prompt lies at its class's offset from the container; turn that offset back towards the character.
        double promptHeading = Math.Atan2(type.PromptLocation.Y, type.PromptLocation.X) * 180 / Math.PI;
        double containerYaw = (yaw * 180 / Math.PI) + 180 - (Math.Abs(type.PromptLocation.X) + Math.Abs(type.PromptLocation.Y) < 1 ? 0 : promptHeading);
        containerYaw = ((containerYaw % 360) + 360) % 360;
        container = _raid.Loot.Spawn(type, location, new Rotator(0, Math.Round(containerYaw, 1), 0));
        return container is null ? AdminRefusal.NoContainerIds : AdminRefusal.None;
    }

    /// <summary>
    /// Spawns an item stack in front of the character as a pickup anyone may take (<see cref="WorldPickups.Spawn"/>): on the
    /// ground there when the map collision finds one, else just above the character's feet. The item and quantity are
    /// checked as the Host's console checks an added stack: a known technical name, the quantity within its stack size.
    /// </summary>
    /// <param name="technicalName">The item's technical name.</param>
    /// <param name="quantity">The stack's amount.</param>
    /// <param name="spawned">The spawned pickup.</param>
    /// <param name="stackSize">The item's largest stack, once the name is known; 0 otherwise.</param>
    /// <returns>Why it could not, or <see cref="AdminRefusal.None"/>.</returns>
    public AdminRefusal SpawnItem(string technicalName, long quantity, out SpawnedItem? spawned, out long stackSize)
    {
        ArgumentNullException.ThrowIfNull(technicalName);
        spawned = null;
        stackSize = 0;
        LoadoutDefinitions items = _raid.GameData.Items.Definitions;
        if (!items.AssetIds.TryGetValue(technicalName, out long assetId) || !items.ByAsset.TryGetValue(assetId, out ItemDescription? item))
        {
            return AdminRefusal.NoSuchItem;
        }

        stackSize = item.Stackable ? item.MaxAmount : 1;
        if (!items.SupportsCarriedItem(assetId))
        {
            return AdminRefusal.ItemNotCarried;
        }

        if (quantity <= 0 || quantity > stackSize)
        {
            return AdminRefusal.InvalidQuantity;
        }

        AdminRefusal refusal = VitalsRefusal();
        if (refusal != AdminRefusal.None)
        {
            return refusal;
        }

        if (_pickups.ChannelsFull)
        {
            return AdminRefusal.NoPickupChannels;
        }

        double halfHeight = _raid.GameData.Map.PlayerStartCapsule.HalfHeight;
        Vector3D feet = CharacterPosition ?? _member.Spawn.Location with { Z = _member.Spawn.Location.Z - halfHeight };
        double yaw = CharacterYaw ?? (_member.Spawn.Yaw * Math.PI / 180);
        Vector3D ahead = new(feet.X + (SpawnedItemDistance * Math.Cos(yaw)), feet.Y + (SpawnedItemDistance * Math.Sin(yaw)), feet.Z);
        CollisionHit? ground = _raid.Collision?.Raycast(ahead with { Z = feet.Z + halfHeight }, -Vector3.UnitZ, SpawnedItemGroundProbe * halfHeight,
            CollisionChannel.PhysicsBody, CollisionComplexity.Simple);
        Vector3D location = new(Math.Round(ahead.X), Math.Round(ahead.Y), Math.Round((ground?.Point.Z ?? feet.Z) + SpawnedItemLift));
        ContainerItem stack = new(checked((ushort)items.UsableIndex(assetId)), Guid.NewGuid(), checked((int)quantity), 1);
        WorldPickup pickup = _raid.Pickups.Spawn(_member.Id, stack, location, new Rotator(0, Math.Round(yaw * 180 / Math.PI, 1), 0), _raid.WorldSeconds(_raid.Clock()));
        spawned = new SpawnedItem(pickup, ground is not null);
        return AdminRefusal.None;
    }

    /// <summary>Spawns an ARC in front of the character at about head height, facing it.</summary>
    /// <param name="type">The ARC.</param>
    /// <param name="arc">The spawned ARC.</param>
    /// <returns>Why it could not, or <see cref="AdminRefusal.None"/>.</returns>
    public AdminRefusal SpawnArc(ArcClass type, out WorldArc? arc)
    {
        ArgumentNullException.ThrowIfNull(type);
        arc = null;
        if (Phase != DeliveryPhase.Possessed)
        {
            return AdminRefusal.NotPossessed;
        }

        Vector3D feet = CharacterPosition ?? _member.Spawn.Location;
        double yaw = CharacterYaw ?? (_member.Spawn.Yaw * Math.PI / 180);
        double body = _raid.GameData.ArcPopulation.MovementOf(type)?.BodyRadius ?? 0;
        double distance = Math.Max(SpawnedArcDistance, SpawnedArcBodies * body);
        Vector3D location = new(Math.Round(feet.X + (distance * Math.Cos(yaw))), Math.Round(feet.Y + (distance * Math.Sin(yaw))),
            Math.Round(feet.Z + Math.Max(SpawnedArcHeight, SpawnedArcBodies / 2 * body)));
        double facing = (((yaw * 180 / Math.PI) + 180) % 360 + 360) % 360;
        arc = _raid.Arcs.Spawn(type, location, new Rotator(0, Math.Round(facing, 1), 0));
        return arc is null ? AdminRefusal.NoArcIds : AdminRefusal.None;
    }

    /// <summary>
    /// Spawns an ARC at one of the map's spawners (see <see cref="WorldArcs.Spawn(ArcClass, ArcSpawner, IReadOnlyList{SplinePathPlacement}, IArcMovement, Collision.CollisionWorld?, int)"/>):
    /// it flies the spawner's route, or roams around the spawner when it rolls. It acts on the raid, not on the player.
    /// </summary>
    /// <param name="type">The ARC.</param>
    /// <param name="spawner">The spawner's id, ignoring case.</param>
    /// <param name="arc">The spawned ARC.</param>
    /// <returns>Why it could not, or <see cref="AdminRefusal.None"/>.</returns>
    public AdminRefusal SpawnArcAt(ArcClass type, string spawner, out WorldArc? arc)
    {
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(spawner);
        arc = null;
        RaidGameData data = _raid.GameData;
        if (data.ArcSpawners.FirstOrDefault(item => item.Id.Equals(spawner, StringComparison.OrdinalIgnoreCase)) is not { } found)
        {
            return AdminRefusal.NoSuchSpawner;
        }

        if (!found.EnemyTypes.Contains(type.EnemyType, StringComparer.Ordinal))
        {
            return AdminRefusal.SpawnerLacksArc;
        }

        arc = _raid.Arcs.Spawn(type, found, data.Map.SplinePaths, data.ArcPopulation.MovementOf(type)!, _raid.Collision, unchecked((_raid.Seed * 31) + _raid.Arcs.All.Count));
        return arc is null ? AdminRefusal.NoArcIds : AdminRefusal.None;
    }

    /// <summary>
    /// Extracts the player on the spot: at the next tick their round ends as if an elevator had left with them inside,
    /// so they keep their whole loadout.
    /// </summary>
    /// <returns>Why it could not, or <see cref="AdminRefusal.None"/>.</returns>
    public AdminRefusal Extract()
    {
        if (Phase != DeliveryPhase.Possessed)
        {
            return AdminRefusal.NotPossessed;
        }

        if (_member.Vitals.IsDead)
        {
            return AdminRefusal.Dead;
        }

        return _departure.Request() ? AdminRefusal.None : AdminRefusal.Departed;
    }

    /// <summary>
    /// Makes the player vanish or shows them again (<see cref="RaidPlayer.Vanished"/>): ARCs forget them at their next
    /// look, and the other players' clients drop their character until they show again.
    /// </summary>
    /// <param name="vanish">Whether they vanish; null toggles.</param>
    /// <param name="vanished">Whether they are vanished now.</param>
    /// <returns>Why it could not, or <see cref="AdminRefusal.None"/>.</returns>
    public AdminRefusal Vanish(bool? vanish, out bool vanished)
    {
        vanished = _member.Vanished;
        if (_member.Departed)
        {
            return AdminRefusal.Departed;
        }

        vanished = vanish ?? !vanished;
        _member.Vanished = vanished;
        return AdminRefusal.None;
    }

    /// <summary>Despawns every ARC of the raid.</summary>
    /// <returns>How many ARCs were despawned.</returns>
    public int DespawnArcs() => _raid.Arcs.DespawnAll();

    /// <summary>Breaks one part of an ARC (see <see cref="WorldArcs.Break"/>). It acts on the raid, not on the player.</summary>
    /// <param name="index">The ARC's number.</param>
    /// <param name="part">The part: a bone name or a part id.</param>
    /// <param name="partId">The broken part's id.</param>
    /// <returns>Why it could not, or <see cref="AdminRefusal.None"/>.</returns>
    public AdminRefusal BreakArcPart(int index, string part, out int partId)
    {
        ArgumentNullException.ThrowIfNull(part);
        partId = -1;
        if (Arc(index) is not { } arc)
        {
            return AdminRefusal.NoSuchArc;
        }

        partId = _raid.Arcs.Break(arc, part) ?? -1;
        return partId < 0 ? AdminRefusal.ArcUndamaged : AdminRefusal.None;
    }

    /// <summary>Kills an ARC (see <see cref="WorldArcs.Kill"/>). It acts on the raid, not on the player.</summary>
    /// <param name="index">The ARC's number.</param>
    /// <returns>Why it could not, or <see cref="AdminRefusal.None"/>.</returns>
    public AdminRefusal KillArc(int index) =>
        Arc(index) is not { } arc ? AdminRefusal.NoSuchArc : _raid.Arcs.Kill(arc) ? AdminRefusal.None : AdminRefusal.ArcUndamaged;

    /// <summary>
    /// Holds an ARC at an alertness, targeting a player's character, or releases it (see <see cref="WorldArcs.ForceAlertness"/>).
    /// It acts on the raid, not on the player.
    /// </summary>
    /// <param name="index">The ARC's number.</param>
    /// <param name="alertness">The alertness (<see cref="ArcAiState.Idle"/>, <see cref="ArcAiState.Alert"/> or <see cref="ArcAiState.Combat"/>); null releases it.</param>
    /// <param name="target">The player it targets, or null for none.</param>
    /// <returns>Why it could not, or <see cref="AdminRefusal.None"/>.</returns>
    public AdminRefusal ForceArcAlertness(int index, int? alertness, PlayerChannels? target)
    {
        if (Arc(index) is not { } arc)
        {
            return AdminRefusal.NoSuchArc;
        }

        ArcForcedAlertness? forced = alertness is { } held ? new ArcForcedAlertness(held, target?._player.AiTarget ?? 0) : null;
        return _raid.Arcs.ForceAlertness(arc, forced) ? AdminRefusal.None : AdminRefusal.ArcWrecked;
    }

    /// <summary>
    /// Makes an ARC fire one full pattern at this player's character now, whatever its alertness (see
    /// <see cref="WorldArcs.ForceFire"/>).
    /// </summary>
    /// <param name="index">The ARC's number.</param>
    /// <returns>Why it could not, or <see cref="AdminRefusal.None"/>.</returns>
    public AdminRefusal ForceArcFire(int index)
    {
        if (Phase != DeliveryPhase.Possessed)
        {
            return AdminRefusal.NotPossessed;
        }

        if (_departure.Departed)
        {
            return AdminRefusal.Departed;
        }

        if (Arc(index) is not { } arc)
        {
            return AdminRefusal.NoSuchArc;
        }

        return _raid.Arcs.ForceFire(arc, _player.AiTarget) ? AdminRefusal.None : AdminRefusal.ArcCannotFire;
    }

    /// <summary>
    /// Deals damage to the character's body as any hit does (through <see cref="RaidWorld.PlayerDamage"/>, which logs it):
    /// the shield mitigates it and takes its share, and the last health downs the character (or, when damage is not lethal,
    /// health stops at the rules' health floor). The client is shown it as a hit from no one, coming from and landing where
    /// the character is.
    /// </summary>
    /// <param name="amount">The damage before the shield and the player damage multiplier.</param>
    /// <param name="type">The damage type.</param>
    /// <param name="outcome">What the hit did; null when refused.</param>
    /// <returns>Why it could not, or <see cref="AdminRefusal.None"/>.</returns>
    public AdminRefusal Damage(double amount, ArcDamageType type, out PlayerDamageOutcome? outcome)
    {
        outcome = null;
        AdminRefusal refusal = VitalsRefusal();
        if (refusal != AdminRefusal.None)
        {
            return refusal;
        }

        PlayerHit hit = new(type, amount, ArmorZone.Body, _raid.GameData.PlayerHitZones.ZoneMultiplier(ArmorZone.Body));
        Vector3D at = RelevancePosition;
        outcome = _raid.PlayerDamage.Apply(_member, hit, "operator", new PlayerHitSource(0, null, null, at, at, default, _raid.GameData.Data.Names.BulletDamageTag));
        return AdminRefusal.None;
    }

    /// <summary>Heals the character (<see cref="PlayerVitals.Heal"/>).</summary>
    /// <param name="amount">Health to give; null heals to full health.</param>
    /// <param name="healed">The health given.</param>
    /// <param name="health">The character's health afterwards.</param>
    /// <returns>Why it could not, or <see cref="AdminRefusal.None"/>.</returns>
    public AdminRefusal Heal(double? amount, out double healed, out double health)
    {
        PlayerVitals vitals = _member.Vitals;
        AdminRefusal refusal = VitalsRefusal();
        healed = refusal == AdminRefusal.None ? vitals.Heal(amount ?? vitals.MaxHealth) : 0;
        health = vitals.Health;
        return refusal;
    }

    /// <summary>
    /// Downs the character with its full downed health (<see cref="PlayerVitals.Down"/>), whether or not damage is lethal:
    /// it bleeds out unless revived.
    /// </summary>
    /// <param name="dbnoHealth">The character's downed health afterwards.</param>
    /// <returns>Why it could not, or <see cref="AdminRefusal.None"/>.</returns>
    public AdminRefusal Down(out double dbnoHealth)
    {
        AdminRefusal refusal = VitalsRefusal();
        if (refusal == AdminRefusal.None && !_member.Vitals.Down())
        {
            refusal = AdminRefusal.NotAlive;
        }

        dbnoHealth = _member.Vitals.DbnoHealth;
        return refusal;
    }

    /// <summary>Kills the character (<see cref="PlayerVitals.Kill"/>), whether or not damage is lethal: one who is up goes down and dies at once.</summary>
    /// <returns>Why it could not, or <see cref="AdminRefusal.None"/>.</returns>
    public AdminRefusal Kill()
    {
        AdminRefusal refusal = VitalsRefusal();
        if (refusal != AdminRefusal.None)
        {
            return refusal;
        }

        return _member.Vitals.Kill() ? AdminRefusal.None : AdminRefusal.Dead;
    }

    /// <summary>Revives the downed character (<see cref="PlayerVitals.Revive"/>): it gets up with the revive health.</summary>
    /// <param name="health">The character's health afterwards.</param>
    /// <returns>Why it could not, or <see cref="AdminRefusal.None"/>.</returns>
    public AdminRefusal Revive(out double health)
    {
        AdminRefusal refusal = VitalsRefusal();
        if (refusal == AdminRefusal.None && !_member.Vitals.Revive())
        {
            refusal = AdminRefusal.NotDowned;
        }

        health = _member.Vitals.Health;
        return refusal;
    }

    private AdminRefusal VitalsRefusal()
    {
        if (Phase != DeliveryPhase.Possessed)
        {
            return AdminRefusal.NotPossessed;
        }

        return _departure.Departed ? AdminRefusal.Departed : AdminRefusal.None;
    }

    private WorldArc? Arc(int index) => index >= 0 && index < _raid.Arcs.All.Count && !_raid.Arcs.All[index].Destroyed ? _raid.Arcs.All[index] : null;

    // Sends a pending teleport's frame, then holds the other frames until the client reports from the destination
    // (two reports in a row nearer to it than to where the character was) or the wait runs out. Returns whether the
    // character's ordinary frames must wait.
    private bool ServiceTeleport(ReliableSender sender, double now)
    {
        if (_teleport is not { } teleport)
        {
            return false;
        }

        if (teleport.Frame == 0)
        {
            // The character's own setup frames (its first frame and held-item links) go first.
            if (_frames.Frame == 0 || (_player.HeldItems.Count > 0 && !_frames.ItemsLinked))
            {
                return false;
            }

            if (InputFrame is not { } latest || latest <= _frames.Frame || latest > PawnBlackboardFrames.LastTick || _frames.Pending(sender)
                || _member.Weapons.HoldsFrames(latest))
            {
                return true;
            }

            _frames.SendRest(this, sender, latest, teleport.Position, teleport.Yaw, now);
            Teleports++;
            _teleport = teleport with { Frame = latest, SentAt = now };
            return true;
        }

        if (now - teleport.SentAt < TeleportConfirmSeconds
            && (InputFrame is not { } reported || reported <= teleport.Frame + 1 || !Arrived(reported) || !Arrived(reported - 1)))
        {
            return true;
        }

        // The client reports from the destination: the character's simulation starts there again, as the frame put it.
        // The first tick that read a report from there runs again as the restart's first.
        if (InputFrame is { } arrived && arrived > teleport.Frame + 1 && Arrived(arrived) && Arrived(arrived - 1) && _input.Position(arrived - 1) is { } there)
        {
            if (_frames.Movement is { } movement)
            {
                movement.Restart(Math.Max(teleport.Frame, arrived - 3), there, teleport.Yaw);
                while (movement.Frame + 1 < arrived)
                {
                    movement.Advance(_input, _member.Weapons.Armed);
                }
            }
        }

        _teleport = null;
        return false;

        bool Arrived(uint frame) => _input.Position(frame) is { } position
            && DistanceSquared(position, teleport.Position) < DistanceSquared(position, teleport.From);
    }

    private static double DistanceSquared(Vector3D a, Vector3D b) =>
        ((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y)) + ((a.Z - b.Z) * (a.Z - b.Z));

    // An operator teleport: destination, heading in radians and the place the character left; once its frame is sent,
    // the frame's input frame and when it was sent.
    private readonly record struct PendingTeleport(Vector3D Position, double Yaw, Vector3D From, uint Frame = 0, double SentAt = 0);
}
