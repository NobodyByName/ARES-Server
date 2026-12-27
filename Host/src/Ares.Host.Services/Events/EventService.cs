using Ares.Host.Services.Persistence;

namespace Ares.Host.Services.Events;

/// <summary>
/// Persistent backend skeleton for live events, event currencies, and promotions.
/// Client wire endpoints for live events are not decoded yet, so no HTTP routes are wired here.
/// </summary>
public sealed class EventService(HostDatabase database, TimeProvider time)
{
    /// <summary>All configured live event states, ordered by event id.</summary>
    public IReadOnlyList<LiveEventStateRecord> LiveEvents() => database.ListLiveEvents();

    /// <summary>Live events currently active at the service clock.</summary>
    public IReadOnlyList<LiveEventStateRecord> ActiveLiveEvents()
    {
        long now = time.GetUtcNow().ToUnixTimeSeconds();
        return
        [
            .. database.ListLiveEvents().Where(entry =>
                entry.Active
                && (entry.StartsAt is null || entry.StartsAt <= now)
                && (entry.EndsAt is null || now < entry.EndsAt)),
        ];
    }

    /// <summary>The state of <paramref name="eventId"/>, or null when not configured.</summary>
    public LiveEventStateRecord? LiveEvent(string eventId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eventId);
        return database.FindLiveEvent(eventId);
    }

    /// <summary>Creates or updates the state of <paramref name="eventId"/>.</summary>
    public void SetLiveEvent(string eventId, bool active, long? startsAt = null, long? endsAt = null, int phase = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eventId);
        if (startsAt is { } start && endsAt is { } end && end < start)
        {
            throw new ArgumentException("Event end time must be on or after start time", nameof(endsAt));
        }

        database.UpsertLiveEvent(eventId, active, startsAt, endsAt, phase, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>Removes <paramref name="eventId"/> from persistence.</summary>
    /// <returns>True when the event existed and was removed.</returns>
    public bool RemoveLiveEvent(string eventId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eventId);
        return database.DeleteLiveEvent(eventId);
    }

    /// <summary>All event and promotion currency balances of <paramref name="userId"/>.</summary>
    public IReadOnlyList<EventCurrencyBalanceRecord> Currencies(long userId) => database.EventCurrenciesOf(userId);

    /// <summary>The balance of <paramref name="currencyId"/> for <paramref name="userId"/>.</summary>
    public long Balance(long userId, string currencyId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyId);
        return database.EventCurrencyBalanceOf(userId, currencyId);
    }

    /// <summary>Grants <paramref name="amount"/> of <paramref name="currencyId"/> to <paramref name="userId"/>.</summary>
    /// <returns>The updated balance.</returns>
    public long GrantCurrency(long userId, string currencyId, long amount)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        return database.GrantEventCurrency(userId, currencyId, amount, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>Spends <paramref name="amount"/> of <paramref name="currencyId"/> for <paramref name="userId"/> when sufficient.</summary>
    /// <returns>True when the spend succeeded; false when the player does not have enough balance.</returns>
    public bool SpendCurrency(long userId, string currencyId, long amount, out long balance)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        return database.TrySpendEventCurrency(userId, currencyId, amount, time.GetUtcNow().ToUnixTimeSeconds(), out balance);
    }
}
