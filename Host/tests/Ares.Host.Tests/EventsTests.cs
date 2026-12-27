using Ares.Host.Services.Events;
using Ares.Host.Services.Persistence;

namespace Ares.Host.Tests;

public sealed class EventsTests
{
    [Fact]
    public void Catalog_contains_all_live_events_currencies_and_promotions()
    {
        Assert.Equal(
            [
                "DA_Persistence_GenericMedia_LiveEvent_WinterEvent",
                "DA_Persistence_GenericMedia_LiveEvent_MiniatureVoyages",
                "DA_Persistence_GenericMedia_LiveEvent_TheTunnels",
                "DA_Persistence_GenericMedia_LiveEvent_MapUnlock",
                "DA_Persistence_GenericMedia_LiveEvent_03",
                "DA_Persistence_GenericMedia_LiveEvent05",
            ],
            EventCatalog.LiveEvents.Select(entry => entry.Id));

        Assert.Equal(
            [
                "DA_Item_Currency_LiveEventCurrency",
                "DA_Item_Currency_LiveEvent03",
                "DA_Item_Currency_LiveEvent04",
                "DA_Item_Currency_LiveEvent05",
                "DA_Item_Currency_LiveEvent06",
                "DA_Item_Currency_WinterEvent",
            ],
            EventCatalog.Currencies.Select(entry => entry.Id));

        Assert.Equal(
            [
                "DA_Item_Currency_SubwayPromoA",
                "DA_Item_Currency_SubwayPromoB",
                "DA_Item_Currency_SubwayPromoC",
            ],
            EventCatalog.Promotions.Select(entry => entry.Id));

        Assert.True(EventCatalog.IsKnownEvent(EventCatalog.WinterEventId));
        Assert.False(EventCatalog.IsKnownEvent("DA_Persistence_GenericMedia_Unknown"));
        Assert.True(EventCatalog.IsKnownCurrency(EventCatalog.WinterEventCurrencyId));
        Assert.True(EventCatalog.IsKnownCurrency(EventCatalog.SubwayPromoAId));
        Assert.False(EventCatalog.IsKnownCurrency("DA_Item_Currency_Unknown"));
        Assert.All(EventCatalog.Promotions, promotion => Assert.True(promotion.IsPromotion));
    }

    [Fact]
    public void Live_events_support_upsert_active_window_remove_and_survive_account_deletion()
    {
        using TestDatabase database = new();
        ManualTime time = new(new DateTimeOffset(2026, 12, 27, 12, 0, 0, TimeSpan.Zero));
        EventService events = new(database.Store, time);
        long now = time.GetUtcNow().ToUnixTimeSeconds();

        events.SetLiveEvent(EventCatalog.WinterEventId, active: true, startsAt: now - 60, endsAt: now + 3600, phase: 1);
        events.SetLiveEvent(EventCatalog.TheTunnelsId, active: false, phase: 0);
        events.SetLiveEvent(EventCatalog.MiniatureVoyagesId, active: true, startsAt: now + 600, endsAt: now + 3600, phase: 0);

        Assert.Equal(3, events.LiveEvents().Count);
        Assert.Equal([EventCatalog.WinterEventId], events.ActiveLiveEvents().Select(entry => entry.EventId));
        LiveEventStateRecord? winter = events.LiveEvent(EventCatalog.WinterEventId);
        Assert.NotNull(winter);
        Assert.Equal(1, winter.Phase);

        time.Advance(TimeSpan.FromMinutes(15));
        Assert.Equal(
            [EventCatalog.MiniatureVoyagesId, EventCatalog.WinterEventId],
            events.ActiveLiveEvents().Select(entry => entry.EventId));

        database.Store.DeleteAccount(TestDatabase.UserId);
        Assert.Equal(3, events.LiveEvents().Count);

        Assert.True(events.RemoveLiveEvent(EventCatalog.TheTunnelsId));
        Assert.False(events.RemoveLiveEvent(EventCatalog.TheTunnelsId));
        Assert.Null(events.LiveEvent(EventCatalog.TheTunnelsId));
    }

    [Fact]
    public void Event_currencies_and_promotions_support_grant_atomic_spend_isolation_and_account_deletion()
    {
        using TestDatabase database = new();
        ManualTime time = new(new DateTimeOffset(2026, 12, 27, 12, 0, 0, TimeSpan.Zero));
        EventService events = new(database.Store, time);
        const long First = TestDatabase.UserId;
        const long Second = TestDatabase.UserId + 1;

        Assert.Equal(0, events.Balance(First, EventCatalog.WinterEventCurrencyId));
        Assert.Equal(100, events.GrantCurrency(First, EventCatalog.WinterEventCurrencyId, 100));
        Assert.Equal(150, events.GrantCurrency(First, EventCatalog.WinterEventCurrencyId, 50));
        Assert.Equal(1, events.GrantCurrency(First, EventCatalog.SubwayPromoAId, 1));
        Assert.Equal(25, events.GrantCurrency(Second, EventCatalog.WinterEventCurrencyId, 25));

        Assert.False(events.SpendCurrency(First, EventCatalog.WinterEventCurrencyId, 200, out long unchanged));
        Assert.Equal(150, unchanged);
        Assert.True(events.SpendCurrency(First, EventCatalog.WinterEventCurrencyId, 60, out long remaining));
        Assert.Equal(90, remaining);

        Assert.Equal(
            [EventCatalog.SubwayPromoAId, EventCatalog.WinterEventCurrencyId],
            events.Currencies(First).Select(entry => entry.CurrencyId));
        Assert.Equal(25, events.Balance(Second, EventCatalog.WinterEventCurrencyId));

        database.Store.DeleteAccount(First);
        Assert.Empty(events.Currencies(First));
        Assert.Equal(25, events.Balance(Second, EventCatalog.WinterEventCurrencyId));
    }

    private sealed class ManualTime(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;

        public void Advance(TimeSpan by) => now = now.Add(by);
    }
}
