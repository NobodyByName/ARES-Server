using Ares.Host.Services.Persistence;

namespace Ares.Host.Services.Progression;

/// <summary>
/// Persistent backend runtime for tracking player visits to the 27 real <c>DA_QuestArea_*</c> areas that currently
/// have no trader quest referencing them in <c>content/quests.json</c>. No synthetic quest IDs, rewards, or
/// unconfirmed client wire formats are introduced here.
/// </summary>
public sealed class QuestAreaService(HostDatabase database, TimeProvider time)
{
    /// <summary>The quest area visits recorded for <paramref name="userId"/>, earliest first visit first.</summary>
    public IReadOnlyList<QuestAreaVisitRecord> Visits(long userId) => database.QuestAreaVisitsOf(userId);

    /// <summary>Records a visit to a known unreferenced quest area from <see cref="QuestAreaCatalog"/>.</summary>
    /// <returns>True when this was the player's first visit to <paramref name="areaId"/>.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="areaId"/> is not in <see cref="QuestAreaCatalog"/>.</exception>
    public bool RecordVisit(long userId, string areaId, string? mapId = null)
    {
        if (!QuestAreaCatalog.IsKnown(areaId))
        {
            throw new ArgumentException($"Unknown unreferenced quest area id: '{areaId}'", nameof(areaId));
        }

        return database.RecordQuestAreaVisit(userId, areaId, mapId, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>Returns true when <paramref name="userId"/> has visited <paramref name="areaId"/>.</summary>
    public bool HasVisited(long userId, string areaId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(areaId);
        return database.HasVisitedQuestArea(userId, areaId);
    }

    /// <summary>Returns tracked unreferenced quest areas that <paramref name="userId"/> has not yet visited.</summary>
    public IReadOnlyList<QuestAreaEntry> UnvisitedAreas(long userId, string? mapGroup = null)
    {
        HashSet<string> visited = [.. database.QuestAreaVisitsOf(userId).Select(record => record.AreaId)];
        IEnumerable<QuestAreaEntry> candidates = mapGroup is null ? QuestAreaCatalog.UnreferencedAreas : QuestAreaCatalog.ForMapGroup(mapGroup);
        return [.. candidates.Where(entry => !visited.Contains(entry.AreaId))];
    }
}
