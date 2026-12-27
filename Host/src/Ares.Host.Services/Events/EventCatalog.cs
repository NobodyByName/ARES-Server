namespace Ares.Host.Services.Events;

/// <summary>Static definition of a live event from the game's content map.</summary>
public sealed record LiveEventDefinition(string Id, string Name, string? CurrencyId = null);

/// <summary>Static definition of an event or promotion currency from the game's content map.</summary>
public sealed record EventCurrencyDefinition(string Id, string Name, bool IsPromotion = false);

/// <summary>
/// Known live events, event currencies, and promotions defined in <c>docs/content-map/content.js</c>.
/// </summary>
public static class EventCatalog
{
    public const string WinterEventId = "DA_Persistence_GenericMedia_LiveEvent_WinterEvent";
    public const string MiniatureVoyagesId = "DA_Persistence_GenericMedia_LiveEvent_MiniatureVoyages";
    public const string TheTunnelsId = "DA_Persistence_GenericMedia_LiveEvent_TheTunnels";
    public const string MapUnlockId = "DA_Persistence_GenericMedia_LiveEvent_MapUnlock";
    public const string LiveEvent03Id = "DA_Persistence_GenericMedia_LiveEvent_03";
    public const string LiveEvent05Id = "DA_Persistence_GenericMedia_LiveEvent05";

    public const string LiveEventCurrencyId = "DA_Item_Currency_LiveEventCurrency";
    public const string LiveEventCurrency03Id = "DA_Item_Currency_LiveEvent03";
    public const string LiveEventCurrency04Id = "DA_Item_Currency_LiveEvent04";
    public const string LiveEventCurrency05Id = "DA_Item_Currency_LiveEvent05";
    public const string LiveEventCurrency06Id = "DA_Item_Currency_LiveEvent06";
    public const string WinterEventCurrencyId = "DA_Item_Currency_WinterEvent";

    public const string SubwayPromoAId = "DA_Item_Currency_SubwayPromoA";
    public const string SubwayPromoBId = "DA_Item_Currency_SubwayPromoB";
    public const string SubwayPromoCId = "DA_Item_Currency_SubwayPromoC";

    public static IReadOnlyList<LiveEventDefinition> LiveEvents { get; } =
    [
        new(WinterEventId, "Winter Event", WinterEventCurrencyId),
        new(MiniatureVoyagesId, "Miniature Voyages"),
        new(TheTunnelsId, "The Tunnels"),
        new(MapUnlockId, "Map unlock event"),
        new(LiveEvent03Id, "Live event 3", LiveEventCurrency03Id),
        new(LiveEvent05Id, "Live event 5", LiveEventCurrency05Id),
    ];

    public static IReadOnlyList<EventCurrencyDefinition> Currencies { get; } =
    [
        new(LiveEventCurrencyId, "Live event currency"),
        new(LiveEventCurrency03Id, "Live event currency 3"),
        new(LiveEventCurrency04Id, "Live event currency 4"),
        new(LiveEventCurrency05Id, "Live event currency 5"),
        new(LiveEventCurrency06Id, "Live event currency 6"),
        new(WinterEventCurrencyId, "Winter event currency"),
    ];

    public static IReadOnlyList<EventCurrencyDefinition> Promotions { get; } =
    [
        new(SubwayPromoAId, "Subway promotion A", IsPromotion: true),
        new(SubwayPromoBId, "Subway promotion B", IsPromotion: true),
        new(SubwayPromoCId, "Subway promotion C", IsPromotion: true),
    ];

    private static readonly HashSet<string> s_eventIds = new(LiveEvents.Select(entry => entry.Id), StringComparer.Ordinal);
    private static readonly HashSet<string> s_currencyIds = new(
        Currencies.Concat(Promotions).Select(entry => entry.Id),
        StringComparer.Ordinal);

    /// <summary>True when <paramref name="eventId"/> is a known live event.</summary>
    public static bool IsKnownEvent(string eventId) => s_eventIds.Contains(eventId);

    /// <summary>True when <paramref name="currencyId"/> is a known event or promotion currency.</summary>
    public static bool IsKnownCurrency(string currencyId) => s_currencyIds.Contains(currencyId);
}
