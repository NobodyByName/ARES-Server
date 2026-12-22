using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.World;

/// <summary>How an announcement ranks against the others a client has to show (<c>EAnnouncementPriority</c>).</summary>
public enum AnnouncementPriority : byte
{
    /// <summary>Shown first.</summary>
    Critical = 0,

    Normal = 1,
    Secondary = 2,
}

/// <summary>An announcement of the time left in a raid (<c>FStageTimeAnnouncementInfoData</c>).</summary>
/// <param name="TimeLeft">Seconds left, as players see them, at which it is made.</param>
/// <param name="Tag">Tag of the announcement.</param>
/// <param name="DialogueTag">Tag of the dialogue the client plays with it.</param>
public sealed record StageTimeAnnouncement(double TimeLeft, string Tag, string DialogueTag);

/// <summary>
/// The announcements of the time left in a raid. The server names one to each client, which shows its text and picks and
/// plays its voice line by the dialogue tag.
/// </summary>
public static class StageTimeAnnouncements
{
    /// <summary>Name of the player controller's announcement component (class <c>GameModeAnnouncementComponent</c>).</summary>
    public const string ComponentName = "GameModeAnnouncementComponent";

    /// <summary>Seconds a client shows an announcement.</summary>
    public const double DisplaySeconds = 3;

    /// <summary>The announcements' text: the time that remains, which the client fills in.</summary>
    public static StringTableText Format { get; } = new("/Game/Pioneer/UI/Localization/ST_Time.ST_Time", "FORMAT_REMAINING");

    /// <summary>
    /// The announcements, from the first made to the last. The last two come three seconds after the time they name, as on
    /// the official servers.
    /// </summary>
    public static IReadOnlyList<StageTimeAnnouncement> All { get; } =
    [
        new(600, "GameMode.Salvage.Announcement.StageTimer.TenMinutes", "DialogueObject.Time.Ten"),
        new(297, "GameMode.Salvage.Announcement.StageTimer.FiveMinutes", "DialogueObject.Time.Five"),
        new(117, "GameMode.Salvage.Announcement.StageTimer.TwoMinutes", "DialogueObject.Time.Two"),
    ];
}
