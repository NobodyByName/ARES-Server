using System.Globalization;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Players;

/// <summary>
/// What tests and operators read of a player's channels: the client's input and the character simulation, and per
/// family of world actors what the client has, what the player did with it and what the server refused.
/// </summary>
public sealed partial class PlayerChannels
{
    /// <summary>Input payloads that could not be decoded (they never reject the packet carrying them).</summary>
    public int InputDecodeFailures { get; private set; }

    /// <summary>Reason the latest undecoded input payload was rejected, if any.</summary>
    public string? LastInputDecodeError { get; private set; }

    /// <summary>How far the client's input frames ran ahead of the raid's clock, once some had to wait for it (<see cref="InputPace"/>).</summary>
    public string? InputAhead => _pace.Ahead;

    /// <summary>The newest weapon controls the client sent: what it holds or wants to equip.</summary>
    public WeaponInput? LatestWeaponInput { get; private set; }

    /// <summary>The object the client focuses in its latest input frame (its prompt shows), or 0.</summary>
    public ulong InputFocus => _input.Focus;

    /// <summary>The character position the client predicted in its latest input frame, if any.</summary>
    public Vector3D? InputPosition => InputFrame is { } frame ? _input.Position(frame) : null;

    /// <summary>The heading of the client's control rotation in its latest input frame, in radians, if any.</summary>
    public double? InputYaw => InputFrame is { } frame ? _input.Yaw(frame) : null;

    /// <summary>Pawn blackboard frames sent (the first frame and focus updates).</summary>
    public int BlackboardFrames => _frames.BlackboardFrames;

    /// <summary>
    /// The character's time offset in its newest frame (see <see cref="PawnBlackboard.TimeOffsetField"/>), or null
    /// before its first frame.
    /// </summary>
    public long? TimeOffset => _frames.TimeOffset;

    /// <summary>The character's simulated state after the latest simulated input frame, or null before the reset frame.</summary>
    public CharacterState? SimulatedCharacter => _frames.Movement?.Latest;

    /// <summary>Input frames the character simulation ran without the client's input.</summary>
    public int MissingInputFrames => _frames.Movement?.MissingFrames ?? 0;

    /// <summary>Delivered input frames that asked for a shoulder swap.</summary>
    public int ShoulderSwapRequests => _frames.Movement?.ShoulderSwapRequests ?? 0;

    /// <summary>Simulated frames after which the character continued from the position its client reported.</summary>
    public int PositionReseeds => _frames.Movement?.Reseeds ?? 0;

    /// <summary>The same frames by what they were like.</summary>
    public PositionReseedCounts PositionReseedCounts => _frames.Movement?.ReseedCounts ?? default;

    /// <summary>The latest such frame.</summary>
    public PositionReseed? LastPositionReseed => _frames.Movement?.LastReseed;

    /// <summary>Largest distance the simulation was off on such a frame.</summary>
    public double WorstPositionReseed => _frames.Movement?.WorstReseed ?? 0;

    /// <summary>Door presses applied.</summary>
    public int DoorPresses => _doors.Presses;

    /// <summary>Door requests ignored (not a press, door not open on this connection, or still moving).</summary>
    public int IgnoredDoorRequests => _doors.IgnoredRequests;

    /// <summary>Door breaches started.</summary>
    public int DoorBreaches => _doors.Breaches;

    /// <summary>Door breaches this player stopped by moving.</summary>
    public int CancelledBreaches => _doors.CancelledBreaches;

    /// <summary>Request values received on breach buttons, with their counts (a hold sends more than a press).</summary>
    public IReadOnlyDictionary<int, int> BreachRequests => _doors.BreachRequests;

    /// <summary>Doors unlocked.</summary>
    public int DoorUnlocks => _doors.Unlocks;

    /// <summary>Unlock presses refused because the player lacked the unlock items.</summary>
    public int MissingDoorKeys => _doors.MissingKeys;

    /// <summary>Request values received on unlock buttons, with their counts.</summary>
    public IReadOnlyDictionary<int, int> UnlockRequests => _doors.UnlockRequests;

    /// <summary>Whole-stack inventory swaps accepted.</summary>
    public int InventoryMoves { get; private set; }

    public int ShotsFired => _member.Weapons.ShotsFired;
    public int ReloadsCompleted => _member.Weapons.ReloadsCompleted;

    /// <summary>Accepted requests to draw a quick-use item.</summary>
    public int QuickItemRequests => _member.Weapons.QuickItemRequests;

    /// <summary>Snap Hook throws (each costs gadget power).</summary>
    public int HookThrows => _member.Weapons.HookThrows;

    /// <summary>Times pawn frames started being withheld because a thrown Snap Hook was out.</summary>
    public int QuickItemHolds => _frames.QuickItemHolds;

    /// <summary>The latest such hold: the first and the last withheld frame tick (none while it lasts).</summary>
    public (uint From, uint? To)? LastQuickItemHold => _frames.LastQuickItemHold;

    /// <summary>Network id of the client's object of the equipped shield item, once its creation started; null without one.</summary>
    public ulong? ArmorItemObject => _frames.ArmorItemObject;

    /// <summary>Inventory requests rejected and corrected.</summary>
    public int RejectedInventoryRequests { get; private set; }

    /// <summary>
    /// The latest rejected inventory requests, oldest first, as type from->to (container r revision/slot) xamount
    /// reason@input frame.
    /// </summary>
    public IReadOnlyList<string> RejectedInventoryLog => _rejectedInventory;

    /// <summary>The latest reload starts, interruptions and completions of the gun in hand.</summary>
    public IReadOnlyList<string> ReloadLog => _member.Weapons.ReloadLog;

    /// <summary>Ladders whose climbable actor and interactions this client has.</summary>
    public int LaddersReady => _ladders.Ready;

    /// <summary>Ladders whose delivery started and has not finished.</summary>
    public int LaddersInProgress => _ladders.InProgress;

    /// <summary>Rideable ziplines whose attach interaction this client has.</summary>
    public int ZiplinesReady => _ziplines.Ready;

    /// <summary>Attach presses on ziplines this client has.</summary>
    public int ZiplineAttaches => _ziplines.Attaches;

    /// <summary>Loot containers whose actor and search interaction this client has.</summary>
    public int LootReady => _loot.Ready;

    /// <summary>Whether this client has a loot container (it keeps it while the container is dormant).</summary>
    /// <param name="container">Container index.</param>
    /// <returns>True once the container's state reached the client.</returns>
    public bool HasLoot(int container) => _loot.Has(container);

    /// <summary>Loot channels open now (or on the way): containers being delivered or updated.</summary>
    public int LootChannelsInUse => _loot.ChannelsInUse;

    /// <summary>Loot channel opens so far: first deliveries and state changes.</summary>
    public int LootChannelOpens => _loot.ChannelOpens;

    /// <summary>Loot containers whose channel the client closed: they are not delivered again to this player.</summary>
    public int LootFailed => _loot.Failed;

    /// <summary>
    /// The first loot containers whose channel the client closed, oldest first, as source:class@stage (the step whose
    /// bunch the channel was on: Spawning = the open, Naming = the component names, Open = a state).
    /// </summary>
    public IReadOnlyList<string> LootFailures => _loot.Failures;

    /// <summary>Loot containers relevant to the player that the client does not have yet.</summary>
    public int LootWaiting => _loot.Waiting(this);

    /// <summary>First openings of the raid's containers with what they held, oldest first.</summary>
    public IReadOnlyList<string> LootEvents => _raid.LootStates.Events;

    /// <summary>Describes a container of the raid and what it holds now.</summary>
    /// <param name="index">Container index.</param>
    /// <returns>One line.</returns>
    public string DescribeLoot(int index) => _raid.LootStates.Describe(index);

    /// <summary>Searches started on loot containers.</summary>
    public int LootSearches => _loot.Searches;

    /// <summary>Searches the player stopped by moving.</summary>
    public int CancelledSearches => _loot.CancelledSearches;

    /// <summary>Loot containers opened by this player.</summary>
    public int LootOpens => _loot.Opens;

    /// <summary>Other players' bodies opened by this player.</summary>
    public int BodyOpens => _bodyLoot.Opens;

    /// <summary>Downed characters this player knocked out.</summary>
    public int Knockouts => _knockouts.Completed;

    /// <summary>Knockouts this player started that stopped before completing.</summary>
    public int InterruptedKnockouts => _knockouts.Interrupted;

    /// <summary>Presses on downed characters' knockout or revive interactions this player was refused.</summary>
    public int RefusedDownedInteractions => _knockouts.Refused;

    /// <summary>Requests received on loot search interactions, oldest first, as request@input frame.</summary>
    public IReadOnlyList<string> LootRequests => _loot.Requests;

    /// <summary>Items this player dropped into the world.</summary>
    public int ItemsDropped => _pickups.ItemsDropped;

    /// <summary>Pickup requests of this player that took items.</summary>
    public int PickupsTaken => _pickups.Taken;

    /// <summary>Pickups whose actor and interaction this client has.</summary>
    public int PickupsReady => _pickups.Ready;

    /// <summary>Whether this client has a pickup (it keeps it while the pickup is dormant).</summary>
    /// <param name="pickup">Pickup index.</param>
    /// <returns>True once the pickup reached the client and until it is destroyed there.</returns>
    public bool HasPickup(int pickup) => _pickups.Has(pickup);

    /// <summary>Pickup channels open now (or on the way).</summary>
    public int PickupChannelsInUse => _pickups.ChannelsInUse;

    /// <summary>Whether this client has a downed raider's flare launcher open.</summary>
    /// <param name="flare">Flare index.</param>
    /// <returns>True from the launcher's spawn reaching the client until its channel closes.</returns>
    public bool HasFlareLauncher(int flare) => _flares.HasLauncher(flare);

    /// <summary>Whether this client has a downed raider's flare open.</summary>
    /// <param name="flare">Flare index.</param>
    /// <returns>True from the flare's spawn reaching the client until its channel closes.</returns>
    public bool HasFlare(int flare) => _flares.HasFlare(flare);

    /// <summary>Flare launcher and flare channels open now (or on the way).</summary>
    public int FlareChannelsInUse => _flares.ChannelsInUse;

    /// <summary>Missile channels open now (or on the way).</summary>
    public int MissileChannelsInUse => _missiles.ChannelsInUse;

    /// <summary>Channels of arriving ARCs' smoke trails open now (or on the way).</summary>
    public int ArrivalChannelsInUse => _arrivals.ChannelsInUse;

    /// <summary>Channels of burning ground open now (or on the way).</summary>
    public int FirePatchChannelsInUse => _firePatches.ChannelsInUse;

    /// <summary>Requests received on pickup interactions, oldest first, as pickup:request@input frame.</summary>
    public IReadOnlyList<string> PickupRequests => _pickups.Requests;

    /// <summary>What happened to the raid's pickups, oldest first.</summary>
    public IReadOnlyList<string> PickupEvents => _raid.Pickups.Events;

    /// <summary>ARCs whose actor and ability system this client has.</summary>
    public int ArcsReady => _arcs.Ready;

    /// <summary>ARC blackboard frames sent to this client after the first ones, and how many it confirmed.</summary>
    public (int Sent, int Confirmed) ArcFrames => _arcs.Frames;

    /// <summary>Whether this client has an ARC.</summary>
    /// <param name="arc">ARC index.</param>
    /// <returns>True from the ability system's content until the channel closes.</returns>
    public bool HasArc(int arc) => _arcs.Has(arc);

    /// <summary>ARC channels open now (or on the way).</summary>
    public int ArcChannelsInUse => _arcs.ChannelsInUse;

    /// <summary>ARCs whose channel the client refused, as index@stage.</summary>
    public IReadOnlyList<string> ArcFailures => _arcs.Failures;

    /// <summary>Counts of the damage the raid's ARCs took (raid-wide).</summary>
    public ArcDamageCounts ArcDamage => _raid.Arcs.DamageCounts;

    /// <summary>Extraction points whose state and buttons this client has.</summary>
    public int ExtractionPointsReady => _extraction.Ready;

    /// <summary>
    /// Extraction point states this client has, by index: the state (Called while the call press runs) and the
    /// server world time it started, with the descend switch held (+switch@press, ~hold@hold start once the hold runs)
    /// or, once the extraction point left, the one that sent it (^switch).
    /// </summary>
    public string ExtractionPointStates => _extraction.States;

    /// <summary>Calls of an extraction point by this player.</summary>
    public int ExtractionCalls => _extraction.Calls;

    /// <summary>Extraction point state changes this client got, oldest first, as index:state@server time (see <see cref="ExtractionPointStates"/>).</summary>
    public IReadOnlyList<string> ExtractionPointChanges => _extraction.Changes;

    /// <summary>Descend holds started by this player.</summary>
    public int Descents => _extraction.Descents;

    /// <summary>Descend holds this player stopped by moving.</summary>
    public int CancelledDescents => _extraction.CancelledDescents;

    /// <summary>Descend holds of this player that sent an extraction point off.</summary>
    public int CompletedDescents => _extraction.CompletedDescents;

    /// <summary>
    /// Players inside each extraction point when it last left (its doors closed), as index@server time the doors started
    /// closing:user ids.
    /// </summary>
    public string ExtractionDepartures => string.Join(", ", _raid.Extraction.Points
        .Select(point => (point.Index, Departure: _raid.ExtractionStates.Departure(point.Index)))
        .Where(entry => entry.Departure is not null)
        .Select(entry => $"{entry.Index}@{entry.Departure!.At.ToString("0.000", CultureInfo.InvariantCulture)}:{string.Join(' ', entry.Departure.Players)}"));

    /// <summary>Raider hatches whose state and interactions this client has.</summary>
    public int HatchesReady => _hatches.Ready;

    /// <summary>Raider hatch states this client has, by hatch index, as hatch:state@server world time it started.</summary>
    public string HatchStates => _hatches.States;

    /// <summary>Raider hatches unlocked by this player.</summary>
    public int HatchUnlocks => _hatches.Unlocks;

    /// <summary>Hatch unlock presses refused because the player lacked the key.</summary>
    public int MissingHatchKeys => _hatches.MissingKeys;

    /// <summary>Times this player started leaving through a raider hatch.</summary>
    public int HatchExits => _hatches.Exits;

    /// <summary>MultiProbe consoles whose state this client has.</summary>
    public int ProbesReady => _probes.Ready;

    /// <summary>
    /// The MultiProbe points this client has, as console:state@server world time it started, then each capsule as
    /// #number:state@the time its animation ends+players in its pods.
    /// </summary>
    public string ProbeStates => _probes.States;

    /// <summary>
    /// What this player did with the MultiProbe points: capsules called, times they started to get into a pod, stopped by
    /// moving, were in one and got out again.
    /// </summary>
    public string ProbeUse => $"calls={_probes.Calls} entries={_probes.Entries} cancelled={_probes.CancelledEntries} boardings={_probes.Boardings} exits={_probes.Exits}";

    /// <summary>
    /// The Hidden Bunker: the antennas this client has, those activated in the raid, this player's holds that succeeded or
    /// were cancelled, and the consoles this client has and those whose data was retrieved; empty in a raid without it.
    /// </summary>
    public string Bunker => _raid.Bunker is { } bunker
        ? $"ready={_bunker.Ready} activated={bunker.Activations} opened={bunker.Opened} completed={_bunker.Completed} cancelled={_bunker.Cancelled}"
            + $" consoles={_downloads.Ready} retrieved={_raid.Downloads?.Retrieved.Count}"
        : "";

    /// <summary>
    /// The map's power circuits, such as the Locked Gate's: the switches and relays this client has, the switches turned on in
    /// the raid and by this player, and uses refused for want of an item; empty in a raid without any.
    /// </summary>
    public string Circuits => _raid.Circuits is { } circuits
        ? $"ready={_circuits.Ready} on={circuits.Engaged} own={_circuits.Engaged} missingItems={_circuits.MissingItems}"
        : "";

    /// <summary>Antennas of the Hidden Bunker whose state this client has.</summary>
    public int AntennasReady => _bunker.Ready;

    /// <summary>Consoles of the Hidden Bunker whose state this client has.</summary>
    public int ConsolesReady => _downloads.Ready;

    /// <summary>
    /// This player's departure, as extraction point@server time it left (or hatch and its index), then each end-of-round step with its
    /// server time: transition (the client starts its end of round), ready (the client is ready for it), end (the end
    /// of round sent) or fallback (no ready in time: sent back to the main menu). Empty before a departure.
    /// </summary>
    public string Departure => _departure.Summary;

    /// <summary>Requests received on extraction point buttons, oldest first, as extraction point/button request@input frame.</summary>
    public IReadOnlyList<string> ExtractionRequests => _extraction.Requests;

    /// <summary>
    /// Presses on no target or on an object the server does not know, oldest first, as target request@input frame.
    /// </summary>
    public IReadOnlyList<string> UnknownInteractionRequests => _unknownRequests;

    /// <summary>
    /// Presses refused because the character was downed (on an interaction a downed character may not use) or dead,
    /// oldest first, as life state target request@input frame.
    /// </summary>
    public IReadOnlyList<string> RefusedInteractionRequests => _refusedRequests;

    /// <summary>
    /// Bullet hits this player's client reported, by what they landed on (an ARC, anything else known, a spawned actor
    /// the client was never given, or another player's character), and bullet proxy calls that did not decode.
    /// </summary>
    public (int Arc, int Player, int World, int Unresolved, int Undecoded) BulletHitCounts =>
        (_bullets.ArcHits, _bullets.PlayerHits, _bullets.WorldHits, _bullets.UnresolvedHits, _bullets.Undecoded);

    /// <summary>
    /// Client calls received and not handled yet, by name; once there are <see cref="MaxIgnoredCallNames"/> names, calls by
    /// any further name are counted together under <c>other</c>.
    /// </summary>
    public IReadOnlyDictionary<string, int> IgnoredCalls => _ignoredCalls;
}
