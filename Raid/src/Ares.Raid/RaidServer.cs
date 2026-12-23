using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text.Json.Nodes;
using Ares.Common.Logging;
using Ares.Raid.Transport;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Structs.Game.World;

namespace Ares.Raid;

/// <summary>
/// The game socket loop: hands each datagram to the connection layer, sends replies, retries and
/// keepalives. Logs notable events at once, the raid's loot spawn counts once, player phase changes, and a traffic
/// summary every few seconds.
/// </summary>
/// <param name="socket">Bound UDP socket.</param>
/// <param name="connections">The connection layer (used by this loop only).</param>
/// <param name="log">Event log.</param>
/// <param name="clock">Monotonic clock in seconds.</param>
/// <param name="admin">Admin commands, run between packets; null for none.</param>
/// <param name="currentRaid">The raid being served, if any; null to log no raid-level events.</param>
/// <param name="profile">The section times the connection layer and the world add; the traffic summary reports and clears them.</param>
public sealed class RaidServer(Socket socket, RaidConnections connections, JsonEventLog log, Func<double> clock, RaidAdmin? admin = null, Func<RaidWorld?>? currentRaid = null,
    LoopProfile? profile = null)
{
    private const int MaxDatagramBytes = 65536;
    private const double SummaryInterval = 5.0;

    private static readonly HashSet<ConnectionEvent> s_routine =
    [
        ConnectionEvent.Acknowledged,
        ConnectionEvent.ReplySent,
        ConnectionEvent.KeepaliveSent,
        ConnectionEvent.DirectStreamReceived,
        ConnectionEvent.DirectStreamDropped,
        ConnectionEvent.ReplayedPacket,

        // A client keeps sending after its connection was dropped; the traffic summary counts these.
        ConnectionEvent.PacketBeforeHandshake,
    ];

    private readonly Dictionary<ConnectionEvent, int> _counts = [];
    private readonly Dictionary<IPEndPoint, DeliveryPhase> _phases = [];
    private (RaidWorld? World, int Pickups, int LootOpens, int BulletPayloads, int PlayerDamage, int PlayerHealing, int PlayerLife) _raid;

    private int _landingsLogged;
    private double _summaryAt;
    private (long Allocated, int Gen0, int Gen1, int Gen2) _gc = Collections();
    private LoopTimes _receive;
    private LoopTimes _service;
    private LoopTimes _admin;

    /// <summary>Serves until <paramref name="stop"/> is cancelled.</summary>
    /// <param name="stop">Stops the loop.</param>
    public void Run(CancellationToken stop)
    {
        byte[] buffer = new byte[MaxDatagramBytes];

        _summaryAt = clock() + SummaryInterval;
        while (!stop.IsCancellationRequested)
        {
            try
            {
                if (socket.Poll(WaitMicroseconds(), SelectMode.SelectRead))
                {
                    long received = Stopwatch.GetTimestamp();
                    EndPoint remote = new IPEndPoint(IPAddress.Any, 0);
                    int length = socket.ReceiveFrom(buffer, ref remote);
                    ConnectionResult result = connections.Handle(buffer[..length], (IPEndPoint)remote);
                    Send(result, remote);
                    _receive.Add(received);
                }

                long serviced = Stopwatch.GetTimestamp();
                foreach ((IPEndPoint peer, ConnectionResult result) in connections.Poll())
                {
                    Send(result, peer);
                }

                _service.Add(serviced);
                long administered = Stopwatch.GetTimestamp();
                admin?.RunPending();
                _admin.Add(administered);
                Report();
            }
            catch (SocketException error)
            {
                // A peer that went away (an unreachable-port report) must not stop the server.
                log.Write("socket_error", error.SocketErrorCode.ToString());
            }
            catch (Exception error) when (error is not OutOfMemoryException)
            {
                log.Write(new JsonObject { ["unexpected_error"] = error.GetType().Name, ["message"] = error.Message });
            }
        }
    }

    // Without client traffic the loop wakes for the next server tick (every 50 ms without ticks).
    private int WaitMicroseconds()
    {
        if (connections.NextTickAt is not { } next)
        {
            return connections.ServiceInterval > 0 ? 1000 : 50_000;
        }

        return (int)Math.Clamp((next - clock()) * 1_000_000, 1000, connections.ServiceInterval * 1_000_000);
    }

    private void Send(ConnectionResult result, EndPoint peer)
    {
        if (result.Reply is { } reply)
        {
            socket.SendTo(reply, peer);
        }

        _counts[result.Event] = _counts.GetValueOrDefault(result.Event) + 1;
        if (!s_routine.Contains(result.Event))
        {
            log.Write(new JsonObject { ["raid_event"] = result.Event.ToString(), ["detail"] = result.Detail });
        }
    }

    private void Report()
    {
        ReportRaid();
        ReportPhases();
        ReportTraffic();
    }

    // Raid-level events are logged once each from the raid itself, with its loot spawn summary when the raid appears.
    private void ReportRaid()
    {
        if (currentRaid?.Invoke() is not { } raid)
        {
            return;
        }

        if (_raid.World != raid)
        {
            _raid = (raid, 0, 0, 0, 0, 0, 0);
            _landingsLogged = 0;
            LogLootSpawn(raid);
        }

        foreach (string entry in raid.Pickups.Events.Skip(_raid.Pickups))
        {
            log.Write("raid_pickup", entry);
        }

        // First openings of containers, with what they held.
        foreach (string entry in raid.LootStates.Events.Skip(_raid.LootOpens))
        {
            log.Write("raid_loot_open", entry);
        }

        // Reported bullet hits, and the raw content of the first bullet proxy calls for checking the format.
        foreach (string entry in raid.BulletHits.Events.Take())
        {
            log.Write("raid_bullet_hit", entry);
        }

        foreach (string entry in raid.BulletHits.RawPayloads.Skip(_raid.BulletPayloads))
        {
            log.Write("raid_bullet_call_hex", entry);
        }

        // ARC damage, broken parts and deaths.
        foreach (ArcDamageLogEntry entry in raid.Arcs.DamageEvents.Take())
        {
            log.Write(entry.Name, entry.Entry);
        }

        // ARC alertness and target changes, with their causes.
        foreach (ArcAlertnessLogEntry entry in raid.Arcs.AlertnessEvents.Take())
        {
            log.Write(WorldArcs.AlertnessEventName, entry.ToJson());
        }

        // ARC fire patterns, once their firing ends.
        foreach (ArcShotLogEntry entry in raid.Arcs.ShotEvents.Take())
        {
            log.Write(WorldArcs.ShotEventName, entry.ToJson());
        }

        // Damage to players, from ARCs and operators.
        foreach (string entry in raid.PlayerDamage.Events.Skip(_raid.PlayerDamage))
        {
            log.Write(PlayerDamageLog.EventName, entry);
        }

        // Healing item uses and the ends of heals and repairs over time.
        foreach (string entry in raid.HealingLog.Events.Skip(_raid.PlayerHealing))
        {
            log.Write(PlayerHealingLog.EventName, entry);
        }

        // Life steps: going down, the death and its exit, with world and wall-clock times.
        foreach (string entry in raid.LifeLog.Events.Skip(_raid.PlayerLife))
        {
            log.Write(PlayerLifeLog.EventName, entry);
        }

        // The big landings of the last minutes and the lights in the sky, as each starts.
        foreach (DistantEvent entry in raid.Landings.Events.Skip(_landingsLogged))
        {
            log.Write(entry.Name, entry.Text);
        }

        _landingsLogged = raid.Landings.Events.Count;
        _raid = (raid, raid.Pickups.Events.Count, raid.LootStates.Events.Count, raid.BulletHits.RawPayloads.Count, raid.PlayerDamage.Events.Count,
            raid.HealingLog.Events.Count, raid.LifeLog.Events.Count);
    }

    private void LogLootSpawn(RaidWorld raid)
    {
        LootSpawnCounts loot = raid.Loot.Counts;
        log.Write(new JsonObject
        {
            ["raid_loot"] = new JsonObject
            {
                ["sockets"] = loot.Sockets,
                ["spawned"] = loot.Spawned,
                ["classes"] = loot.Classes,
                ["skipped_inactive_layer"] = loot.InactiveLayer,
                ["skipped_no_container_type"] = loot.NoContainerType,
                ["skipped_unsupported_class"] = loot.Unsupported,
                ["skipped_by_roll"] = loot.SkippedByRoll,
                ["skipped_by_group_cap"] = loot.SkippedByGroupCap,
                ["skipped_by_limiter"] = loot.SkippedByLimiter,
                ["spawned_by_loot_value"] = new JsonObject
                {
                    ["untiered"] = loot.SpawnedByLootValue[PointOfInterestLootValue.Unknown],
                    ["low"] = loot.SpawnedByLootValue[PointOfInterestLootValue.Low],
                    ["medium"] = loot.SpawnedByLootValue[PointOfInterestLootValue.Medium],
                    ["high"] = loot.SpawnedByLootValue[PointOfInterestLootValue.High],
                },
                ["spawners"] = new JsonObject
                {
                    ["spawners"] = loot.Spawners.Spawners,
                    ["run"] = loot.Spawners.Run,
                    ["spawned"] = loot.Spawners.Spawned,
                    ["skipped_group_not_picked"] = loot.Spawners.NotPicked,
                    ["skipped_inactive_layer"] = loot.Spawners.InactiveLayer,
                    ["skipped_class_disabled"] = loot.Spawners.ClassDisabled,
                    ["skipped_class_unsupported"] = loot.Spawners.ClassUnsupported,
                    ["skipped_no_place"] = loot.Spawners.WithoutPlace,
                },
                ["placed"] = Placed(loot.Placed),
                ["seed"] = raid.Loot.Seed,
                ["free_standing"] = FreeStanding(raid.Loot.FreeStanding),
                ["placeholder_classes"] = Placeholders(raid.Loot.Placeholders),
                ["loose"] = Loose(raid.LooseLoot.Counts),
            },
        });
    }

    private void ReportPhases()
    {
        // Runs on every loop pass: the connection list is built once.
        IReadOnlyList<(IPEndPoint Peer, IPlayerChannels? Player)> current = connections.Players;
        foreach ((IPEndPoint peer, IPlayerChannels? player) in current)
        {
            if (player is not PlayerChannels channels || _phases.GetValueOrDefault(peer) == channels.Phase)
            {
                continue;
            }

            _phases[peer] = channels.Phase;
            log.Write("player_phase", channels.Phase.ToString());
        }

        foreach (IPEndPoint gone in _phases.Keys.Where(peer => current.All(entry => !entry.Peer.Equals(peer))).ToArray())
        {
            _phases.Remove(gone);
        }
    }

    private void ReportTraffic()
    {
        double now = clock();
        if (now < _summaryAt)
        {
            return;
        }

        _summaryAt = now + SummaryInterval;
        if (_counts.Count == 0)
        {
            return;
        }

        JsonObject events = [];
        foreach ((ConnectionEvent kind, int count) in _counts.OrderBy(entry => entry.Key))
        {
            events[kind.ToString()] = count;
        }

        JsonArray players = [];
        foreach ((IPEndPoint peer, IPlayerChannels? player) in connections.Players)
        {
            if (player is not PlayerChannels channels)
            {
                continue;
            }

            JsonObject traffic = PlayerTraffic(channels);
            if (connections.TakeDeliveryTimings(peer) is { } delivery)
            {
                traffic["delivery"] = DeliveryTraffic(delivery);
            }

            players.Add(traffic);
        }

        JsonObject loop = new() { ["receive"] = _receive.Take(), ["service"] = _service.Take(), ["admin"] = _admin.Take() };
        JsonObject summary = new() { ["raid_traffic"] = events, ["connections"] = connections.Count, ["players"] = players, ["loop_ms"] = loop };
        if (profile is not null)
        {
            summary["sections_ms"] = Sections(profile.Take());
        }

        summary["gc"] = GarbageCollection();
        if (currentRaid?.Invoke() is { } raid)
        {
            WorldArcs arcs = raid.Arcs;
            summary["arcs"] = new JsonObject
            {
                ["alive"] = arcs.All.Count(arc => !arc.Destroyed),
                ["engaged"] = arcs.All.Count(arc => !arc.Destroyed && arcs.EngagedFlight(arc) is not null),
            };
        }

        log.Write(summary);
        _counts.Clear();
    }

    // Each timed section over the interval, busiest first: runs, total, average and worst in milliseconds, and runs longer
    // than one 30 Hz frame.
    private static JsonObject Sections(IReadOnlyList<LoopSection> sections)
    {
        JsonObject result = [];
        foreach (LoopSection section in sections)
        {
            result[section.Name] = new JsonObject
            {
                ["runs"] = section.Runs,
                ["total"] = Math.Round(section.TotalSeconds * 1000, 1),
                ["average"] = Math.Round(section.TotalSeconds * 1000 / section.Runs, 3),
                ["max"] = Math.Round(section.MaxSeconds * 1000, 3),
                ["slow"] = section.Slow,
            };
        }

        return result;
    }

    // Managed memory allocated and collections of each generation since the last summary.
    private JsonObject GarbageCollection()
    {
        (long Allocated, int Gen0, int Gen1, int Gen2) now = Collections();
        JsonObject result = new()
        {
            ["allocated_mb"] = Math.Round((now.Allocated - _gc.Allocated) / (1024.0 * 1024.0), 1),
            ["gen0"] = now.Gen0 - _gc.Gen0,
            ["gen1"] = now.Gen1 - _gc.Gen1,
            ["gen2"] = now.Gen2 - _gc.Gen2,
        };
        _gc = now;
        return result;
    }

    private static (long Allocated, int Gen0, int Gen1, int Gen2) Collections() =>
        (GC.GetTotalAllocatedBytes(), GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2));

    // Time spent in one part of the socket loop over a summary interval: runs, average and worst in milliseconds, and how
    // many runs took longer than one 30 Hz frame.
    private struct LoopTimes
    {
        private const double SlowSeconds = 1.0 / 30;

        private int _runs;
        private double _totalSeconds;
        private double _maxSeconds;
        private int _slow;

        public void Add(long started)
        {
            double seconds = Stopwatch.GetElapsedTime(started).TotalSeconds;
            _runs++;
            _totalSeconds += seconds;
            _maxSeconds = Math.Max(_maxSeconds, seconds);
            _slow += seconds > SlowSeconds ? 1 : 0;
        }

        public JsonObject Take()
        {
            JsonObject summary = new()
            {
                ["runs"] = _runs,
                ["total"] = Math.Round(_totalSeconds * 1000, 1),
                ["average"] = _runs == 0 ? 0 : Math.Round(_totalSeconds * 1000 / _runs, 3),
                ["max"] = Math.Round(_maxSeconds * 1000, 3),
                ["slow"] = _slow,
            };
            this = default;
            return summary;
        }
    }

    // Reliable delivery over the interval, in milliseconds: queued to acknowledged (average, worst and the worst one's
    // channel), queued to first sent, most sends of one bunch, what still waits, and the bunches too large for one packet:
    // reliable ones were split, unreliable ones (oversized) not sent, nor were those with too many others waiting.
    private static JsonObject DeliveryTraffic(DeliveryTimings delivery) => new()
    {
        ["split"] = delivery.Splits.Count,
        ["largest_split_bits"] = delivery.Splits.LargestBits,
        ["largest_split_channel"] = delivery.Splits.LargestChannel,
        ["oversized"] = delivery.Oversized.Count,
        ["largest_oversized_bits"] = delivery.Oversized.LargestBits,
        ["largest_oversized_channel"] = delivery.Oversized.LargestChannel,
        ["crowded_out"] = delivery.CrowdedOut,
        ["delivered"] = delivery.Delivered,
        ["average_ms"] = Milliseconds(delivery.AverageSeconds),
        ["max_ms"] = Milliseconds(delivery.MaxSeconds),
        ["max_channel"] = delivery.MaxChannel,
        ["max_send_wait_ms"] = Milliseconds(delivery.MaxSendWaitSeconds),
        ["max_attempts"] = delivery.MaxAttempts,
        ["backlog"] = delivery.Backlog,
        ["oldest_pending_ms"] = Milliseconds(delivery.OldestPendingSeconds),
    };

    private static long Milliseconds(double seconds) => (long)Math.Round(seconds * 1000);

    private static JsonObject ReseedKinds(PositionReseedCounts counts) => new()
    {
        ["air"] = counts.Air,
        ["slope"] = counts.Slope,
        ["height"] = counts.Height,
        ["held_back"] = counts.HeldBack,
        ["sideways"] = counts.Sideways,
    };

    // The latest tick the simulation was off on: which way, what the player pressed, and how fast the simulation and the
    // client's character went.
    private static JsonObject ReseedDetail(PositionReseed reseed) => new()
    {
        ["kind"] = reseed.Kind.ToString(),
        ["off"] = new JsonArray(Math.Round(reseed.Error.X, 1), Math.Round(reseed.Error.Y, 1), Math.Round(reseed.Error.Z, 1)),
        ["input"] = new JsonArray((int)reseed.Input.Forward, (int)reseed.Input.Right),
        ["buttons"] = $"0x{(int)reseed.Input.Buttons:x}",
        ["yaw_degrees"] = Math.Round(reseed.Yaw * 180 / Math.PI, 1),
        ["speed"] = Math.Round(reseed.Speed),
        ["reported_speed"] = reseed.ReportedSpeed is { } reported ? Math.Round(reported) : null,
        ["slope_degrees"] = Math.Round(reseed.SlopeDegrees, 1),
    };

    private static JsonObject PlayerTraffic(PlayerChannels channels)
    {
        JsonObject calls = [];
        foreach ((string name, int count) in channels.IgnoredCalls.OrderByDescending(entry => entry.Value).Take(8))
        {
            calls[name] = count;
        }

        return new JsonObject
        {
            ["phase"] = channels.Phase.ToString(),
            ["input_frame"] = channels.InputFrame,
            ["input_position"] = channels.InputPosition is { } position
                ? new JsonArray(Math.Round(position.X), Math.Round(position.Y), Math.Round(position.Z))
                : null,
            ["input_yaw_degrees"] = channels.InputYaw is { } yaw ? Math.Round(yaw * 180 / Math.PI, 1) : null,
            ["input_decode_failures"] = channels.InputDecodeFailures,
            ["input_decode_error"] = channels.LastInputDecodeError,
            ["input_equip_target"] = channels.LatestWeaponInput?.EquipTarget,
            ["input_equip_change"] = channels.LatestWeaponInput?.EquipChange,
            ["input_weapon_flags"] = channels.LatestWeaponInput is { } weapon ? $"0x{weapon.Flags:x}" : null,
            ["blackboard_frames"] = channels.BlackboardFrames,
            ["simulated_speed"] = channels.SimulatedCharacter is { } character
                ? Math.Round(Math.Sqrt((character.Velocity.X * character.Velocity.X) + (character.Velocity.Y * character.Velocity.Y)))
                : null,
            ["simulated_stance"] = channels.SimulatedCharacter?.Stance.ToString(),
            ["simulated_locomotion"] = channels.SimulatedCharacter?.Locomotion.ToString(),
            ["simulated_flashlight"] = channels.SimulatedCharacter?.Flashlight,
            ["shoulder_swap_requests"] = channels.ShoulderSwapRequests,
            ["simulated_shoulder_swap"] = channels.SimulatedCharacter?.ShoulderSwapped,
            ["simulated_missing_frames"] = channels.MissingInputFrames,
            ["simulated_airborne"] = channels.SimulatedCharacter?.Body?.Airborne,
            ["position_reseeds"] = channels.PositionReseeds,
            ["position_reseed_worst"] = Math.Round(channels.WorstPositionReseed, 1),
            ["position_reseed_last"] = channels.LastPositionReseed is { } reseed
                ? new JsonArray(reseed.Frame, Math.Round(reseed.Distance, 1), reseed.Airborne ? "air" : "ground")
                : null,
            ["position_reseed_kinds"] = ReseedKinds(channels.PositionReseedCounts),
            ["position_reseed_detail"] = channels.LastPositionReseed is { } latest ? ReseedDetail(latest) : null,
            ["door_presses"] = channels.DoorPresses,
            ["ignored_door_requests"] = channels.IgnoredDoorRequests,
            ["door_breaches"] = channels.DoorBreaches,
            ["cancelled_breaches"] = channels.CancelledBreaches,
            ["breach_requests"] = string.Join(' ', channels.BreachRequests.OrderBy(entry => entry.Key).Select(entry => $"{entry.Key}x{entry.Value}")),
            ["door_unlocks"] = channels.DoorUnlocks,
            ["missing_door_keys"] = channels.MissingDoorKeys,
            ["unlock_requests"] = string.Join(' ', channels.UnlockRequests.OrderBy(entry => entry.Key).Select(entry => $"{entry.Key}x{entry.Value}")),
            ["inventory_moves"] = channels.InventoryMoves,
            ["shots_fired"] = channels.ShotsFired,
            ["bullet_hits"] = new JsonObject
            {
                ["arc"] = channels.BulletHitCounts.Arc,
                ["player"] = channels.BulletHitCounts.Player,
                ["world"] = channels.BulletHitCounts.World,
                ["unresolved"] = channels.BulletHitCounts.Unresolved,
                ["undecoded"] = channels.BulletHitCounts.Undecoded,
            },
            ["reloads_completed"] = channels.ReloadsCompleted,
            ["reload_log"] = string.Join(", ", channels.ReloadLog),
            ["quick_item_requests"] = channels.QuickItemRequests,
            ["hook_throws"] = channels.HookThrows,
            ["quick_item_frame_holds"] = channels.QuickItemHolds,
            ["quick_item_last_hold"] = channels.LastQuickItemHold is { } hold ? new JsonArray(hold.From, hold.To) : null,
            ["rejected_inventory_requests"] = channels.RejectedInventoryRequests,
            ["rejected_inventory_log"] = string.Join(", ", channels.RejectedInventoryLog),
            ["emote_activations"] = channels.EmoteActivations,
            ["rejected_emote_calls"] = channels.RejectedEmoteCalls,
            ["ladders_ready"] = channels.LaddersReady,
            ["ladders_in_progress"] = channels.LaddersInProgress,
            ["ziplines_ready"] = channels.ZiplinesReady,
            ["zipline_attaches"] = channels.ZiplineAttaches,
            ["loot_ready"] = channels.LootReady,
            ["loot_waiting"] = channels.LootWaiting,
            ["loot_failed"] = channels.LootFailed,
            ["loot_failures"] = string.Join(' ', channels.LootFailures),
            ["loot_channels"] = channels.LootChannelsInUse,
            ["loot_channel_opens"] = channels.LootChannelOpens,
            ["loot_requests"] = string.Join(' ', channels.LootRequests),
            ["items_dropped"] = channels.ItemsDropped,
            ["pickups_taken"] = channels.PickupsTaken,
            ["pickups_ready"] = channels.PickupsReady,
            ["pickup_channels"] = channels.PickupChannelsInUse,
            ["pickup_requests"] = string.Join(' ', channels.PickupRequests),
            ["arcs_ready"] = channels.ArcsReady,
            ["arc_channels"] = channels.ArcChannelsInUse,
            ["arc_frames"] = $"{channels.ArcFrames.Sent} sent, {channels.ArcFrames.Confirmed} confirmed",
            ["arc_failures"] = string.Join(' ', channels.ArcFailures),
            ["arc_damage"] = new JsonObject
            {
                ["hits"] = channels.ArcDamage.Hits,
                ["collisions"] = channels.ArcDamage.Collisions,
                ["parts_destroyed"] = channels.ArcDamage.PartsDestroyed,
                ["deaths"] = channels.ArcDamage.Deaths,
            },
            ["extraction_points_ready"] = channels.ExtractionPointsReady,
            ["extraction_point_states"] = channels.ExtractionPointStates,
            ["extraction_calls"] = channels.ExtractionCalls,
            ["extraction_point_changes"] = string.Join(", ", channels.ExtractionPointChanges),
            ["descents"] = channels.Descents,
            ["cancelled_descents"] = channels.CancelledDescents,
            ["completed_descents"] = channels.CompletedDescents,
            ["extraction_departures"] = channels.ExtractionDepartures,
            ["departure"] = channels.Departure,
            ["extraction_requests"] = string.Join(", ", channels.ExtractionRequests),
            ["hatches_ready"] = channels.HatchesReady,
            ["hatch_states"] = channels.HatchStates,
            ["hatch_unlocks"] = channels.HatchUnlocks,
            ["missing_hatch_keys"] = channels.MissingHatchKeys,
            ["hatch_exits"] = channels.HatchExits,
            ["probes_ready"] = channels.ProbesReady,
            ["probe_states"] = channels.ProbeStates,
            ["probe_use"] = channels.ProbeUse,
            ["bunker"] = channels.Bunker,
            ["unknown_interaction_requests"] = string.Join(", ", channels.UnknownInteractionRequests),
            ["refused_interaction_requests"] = string.Join(", ", channels.RefusedInteractionRequests),
            ["knockouts"] = channels.Knockouts,
            ["interrupted_knockouts"] = channels.InterruptedKnockouts,
            ["refused_downed_interactions"] = channels.RefusedDownedInteractions,
            ["unhandled_calls"] = calls,
        };
    }

    private static JsonArray FreeStanding(IReadOnlyList<FreeStandingContainer> containers)
    {
        JsonArray entries = [];
        foreach (FreeStandingContainer container in containers)
        {
            entries.Add(new JsonObject
            {
                ["class"] = container.Class,
                ["area"] = container.Area,
                ["parent_area"] = container.ParentArea,
                ["location"] = new JsonArray(Math.Round(container.Location.X), Math.Round(container.Location.Y), Math.Round(container.Location.Z)),
            });
        }

        return entries;
    }

    private static JsonObject Placeholders(IReadOnlyDictionary<string, int> classes)
    {
        JsonObject entries = [];
        foreach ((string name, int count) in classes)
        {
            entries[name] = count;
        }

        return entries;
    }

    private static JsonObject Loose(LooseLootCounts counts) => new()
    {
        ["sockets"] = counts.Sockets,
        ["spawned"] = counts.Spawned,
        ["grounded"] = counts.Grounded,
        ["skipped_inactive_layer"] = counts.InactiveLayer,
        ["skipped_nothing_to_hold"] = counts.NothingToHold,
        ["skipped_by_roll"] = counts.SkippedByRoll,
        ["skipped_by_limiter"] = counts.SkippedByLimiter,
        ["decided_by_rule"] = counts.DecidedByRule,
        ["spawned_by_loot_value"] = new JsonObject
        {
            ["untiered"] = counts.SpawnedByLootValue[PointOfInterestLootValue.Unknown],
            ["low"] = counts.SpawnedByLootValue[PointOfInterestLootValue.Low],
            ["medium"] = counts.SpawnedByLootValue[PointOfInterestLootValue.Medium],
            ["high"] = counts.SpawnedByLootValue[PointOfInterestLootValue.High],
        },
    };

    private static JsonObject Placed(LootPlacedCounts counts) => new()
    {
        ["containers"] = counts.Containers,
        ["spawned"] = counts.Spawned,
        ["skipped_inactive_layer"] = counts.InactiveLayer,
        ["skipped_unsupported_class"] = counts.Unsupported,
        ["skipped_no_container_type"] = counts.NoContainerType,
        ["skipped_by_roll"] = counts.SkippedByRoll,
    };
}
