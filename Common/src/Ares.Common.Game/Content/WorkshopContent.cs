using System.Text.Json.Serialization;
using Ares.Structs.Backend.Progression;

namespace Ares.Common.Game.Content;

/// <summary>
/// The workshop structure of <see cref="AresContent.WorkshopFile"/>: the root item, the room slot it lists, the rooms the
/// slot can hold, the station slots of a room and the stations, each level of a station an item of its own that upgrades
/// into the next.
/// </summary>
public sealed class WorkshopContent
{
    private readonly Dictionary<long, long> _firstLevels = [];

    internal WorkshopContent(WorkshopDocument file, Func<string, AresContentException> invalid)
    {
        RootAssetId = file.RootAssetId;
        RoomSlotAssetId = file.RoomSlotAssetId;
        FirstRoomAssetId = file.FirstRoomAssetId;
        Definitions = file.Definitions;
        Dictionary<long, ItemDescription> byAsset = StashContent.Index(file.Definitions, invalid);
        if (!byAsset.TryGetValue(RootAssetId, out ItemDescription? root) || root.SlotConfig is not StructuralItemSlots { SlotAssetIds: [var listed] } || listed != RoomSlotAssetId)
        {
            throw invalid($"root {RootAssetId} must be defined with roomSlot {RoomSlotAssetId} as its only slot");
        }

        if (!byAsset.TryGetValue(RoomSlotAssetId, out ItemDescription? slot) || slot.SlotConfig is not SingleItemSlot { IsRequired: true } rooms
            || !rooms.AllowedSlotAssetIds.Contains(FirstRoomAssetId))
        {
            throw invalid($"roomSlot {RoomSlotAssetId} must be defined as a required single slot that allows firstRoom {FirstRoomAssetId}");
        }

        if (!byAsset.TryGetValue(FirstRoomAssetId, out ItemDescription? first) || first.SlotConfig is not ItemSlotArray { NumberOfSlots: > 0 } layout)
        {
            throw invalid($"firstRoom {FirstRoomAssetId} must be defined with an array of station slots");
        }

        StationSlotAssetId = layout.SlotAssetId;
        if (!byAsset.TryGetValue(StationSlotAssetId, out ItemDescription? stationSlot) || stationSlot.SlotConfig is not SingleItemSlot { IsRequired: false } stations)
        {
            throw invalid($"station slot {StationSlotAssetId} must be defined as an optional single slot");
        }

        // A room upgrades into a room at least as large, so its stations keep their slots.
        Dictionary<long, int> roomSlots = [];
        ItemDescription room = first;
        long smallest = 0;
        while (true)
        {
            if (room.SlotConfig is not ItemSlotArray slots || slots.SlotAssetId != StationSlotAssetId || !rooms.AllowedSlotAssetIds.Contains(room.GameAssetId)
                || slots.NumberOfSlots < smallest || !roomSlots.TryAdd(room.GameAssetId, checked((int)slots.NumberOfSlots)))
            {
                throw invalid($"room {room.GameAssetId} must be defined once in the chain, allowed by roomSlot, with at least as many station slots as the room before");
            }

            smallest = slots.NumberOfSlots;
            if (room.Upgrade is not { NextItemGameAssetId: not 0 } upgrade)
            {
                break;
            }

            CheckUpgrade(room.GameAssetId, upgrade);
            room = byAsset.GetValueOrDefault(upgrade.NextItemGameAssetId) ?? throw invalid($"room {room.GameAssetId} upgrades into {upgrade.NextItemGameAssetId}, which is not defined");
        }

        RoomSlots = roomSlots.AsReadOnly();
        HashSet<long> structure = [RootAssetId, RoomSlotAssetId, StationSlotAssetId, .. roomSlots.Keys];
        ItemDescription[] levels = [.. file.Definitions.Where(definition => !structure.Contains(definition.GameAssetId))];
        if (levels.FirstOrDefault(level => !stations.AllowedSlotAssetIds.Contains(level.GameAssetId) || level.SlotConfig is not (null or NoItemSlots)) is { } misplaced)
        {
            throw invalid($"station {misplaced.GameAssetId} must be allowed by station slot {StationSlotAssetId} and hold no slots");
        }

        HashSet<long> upgraded = [.. levels.Select(level => level.Upgrade?.NextItemGameAssetId ?? 0)];
        foreach (ItemDescription station in levels.Where(level => !upgraded.Contains(level.GameAssetId)))
        {
            ItemDescription level = station;
            while (true)
            {
                if (!_firstLevels.TryAdd(level.GameAssetId, station.GameAssetId))
                {
                    throw invalid($"station {level.GameAssetId} belongs to two upgrade chains");
                }

                if (level.Upgrade is not { NextItemGameAssetId: not 0 } upgrade)
                {
                    break;
                }

                CheckUpgrade(level.GameAssetId, upgrade);
                level = levels.FirstOrDefault(next => next.GameAssetId == upgrade.NextItemGameAssetId)
                    ?? throw invalid($"station {level.GameAssetId} upgrades into {upgrade.NextItemGameAssetId}, which is not a defined station");
            }
        }

        if (levels.FirstOrDefault(level => !_firstLevels.ContainsKey(level.GameAssetId)) is { } looped)
        {
            throw invalid($"the upgrade chain of station {looped.GameAssetId} never starts");
        }

        Currencies = file.Currencies;
        StartingStations = file.StartingStations;
        if (StartingStations.FirstOrDefault(station => !IsStation(station)) is var unknown and not 0)
        {
            throw invalid($"startingStations names {unknown}, which is not a defined station");
        }

        if (StartingStations.Select(FirstLevel).Distinct().Count() != StartingStations.Count || StartingStations.Count > roomSlots[FirstRoomAssetId])
        {
            throw invalid("startingStations must be different stations that fit the first room");
        }

        return;

        void CheckUpgrade(long asset, ItemUpgradeDescription upgrade)
        {
            if (upgrade.Cost is not ItemAmountsOfferCost cost || cost.ItemAmounts.Any(price => price.Amount <= 0))
            {
                throw invalid($"the upgrade of {asset} must cost positive item amounts");
            }
        }
    }

    /// <summary>The top-level item holding the workshop.</summary>
    public long RootAssetId { get; }

    /// <summary>The slot holding the owned room.</summary>
    public long RoomSlotAssetId { get; }

    /// <summary>The room a new workshop starts with.</summary>
    public long FirstRoomAssetId { get; }

    /// <summary>The slot of a room that holds a station.</summary>
    public long StationSlotAssetId { get; }

    /// <summary>The station slots of each room, by room asset id, from the first room on.</summary>
    public IReadOnlyDictionary<long, int> RoomSlots { get; }

    /// <summary>The stations a new workshop has, in slot order.</summary>
    public IReadOnlyList<long> StartingStations { get; }

    /// <summary>Technical names of the currencies only the workshop uses, such as research points.</summary>
    public IReadOnlyList<string> Currencies { get; }

    /// <summary>The workshop structure and every station level, in serving order.</summary>
    public IReadOnlyList<ItemDescription> Definitions { get; }

    /// <summary>Every station level, by asset id, with the first level of its station.</summary>
    public IReadOnlyDictionary<long, long> Stations => _firstLevels.AsReadOnly();

    /// <summary>Whether <paramref name="assetId"/> is a level of a station.</summary>
    public bool IsStation(long assetId) => _firstLevels.ContainsKey(assetId);

    /// <summary>The first level of the station <paramref name="assetId"/> is a level of; it names the station whatever its level.</summary>
    public long FirstLevel(long assetId) => _firstLevels[assetId];
}

/// <summary><c>workshop.json</c>: the workshop structure.</summary>
/// <param name="RootAssetId">The top-level item holding the workshop.</param>
/// <param name="RoomSlotAssetId">The slot holding the owned room.</param>
/// <param name="FirstRoomAssetId">The room a new workshop starts with; a room's upgrade names the next one.</param>
/// <param name="StartingStations">The stations a new workshop has.</param>
/// <param name="Currencies">Technical names of the currencies only the workshop uses.</param>
/// <param name="Definitions">The root, the room slot, the rooms, the station slot and every station level, in serving order.</param>
internal sealed record WorkshopDocument(
    [property: JsonPropertyName("root")] long RootAssetId,
    [property: JsonPropertyName("roomSlot")] long RoomSlotAssetId,
    [property: JsonPropertyName("firstRoom")] long FirstRoomAssetId,
    [property: JsonPropertyName("startingStations")] IReadOnlyList<long> StartingStations,
    [property: JsonPropertyName("currencies")] IReadOnlyList<string> Currencies,
    [property: JsonPropertyName("definitions")] IReadOnlyList<ItemDescription> Definitions);
