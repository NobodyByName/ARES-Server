using Ares.Host.Services.Persistence;

namespace Ares.Host.Services.Social;

/// <summary>
/// Persistent backend skeleton for player inbox mail. The client wire format of
/// <c>POST /v1/shared/inbox/get-messages</c> is not decoded yet, so the route keeps returning an empty object.
/// </summary>
public sealed class MailService(HostDatabase database, TimeProvider time)
{
    /// <summary>The mail messages of <paramref name="userId"/>, newest first.</summary>
    public IReadOnlyList<MailMessageRecord> Messages(long userId, bool includeDeleted = false) =>
        database.MailOf(userId, includeDeleted);

    /// <summary>Delivers a mail message to <paramref name="userId"/> when <paramref name="messageId"/> is not yet stored.</summary>
    /// <returns>True when the message was created; false when it already existed.</returns>
    public bool Send(long userId, string messageId, string sender, string subject, string body)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(messageId);
        ArgumentException.ThrowIfNullOrWhiteSpace(sender);
        ArgumentException.ThrowIfNullOrWhiteSpace(subject);
        ArgumentNullException.ThrowIfNull(body);
        return database.SendMail(userId, messageId, sender, subject, body, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>Marks an unread, non-deleted mail message as read.</summary>
    /// <returns>True when the message changed.</returns>
    public bool MarkRead(long userId, string messageId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(messageId);
        return database.MarkMailRead(userId, messageId, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>Marks an unclaimed, non-deleted mail message as claimed.</summary>
    /// <returns>True when the message changed.</returns>
    public bool MarkClaimed(long userId, string messageId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(messageId);
        return database.MarkMailClaimed(userId, messageId, time.GetUtcNow().ToUnixTimeSeconds());
    }

    /// <summary>Soft-deletes a non-deleted mail message.</summary>
    /// <returns>True when the message changed.</returns>
    public bool Delete(long userId, string messageId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(messageId);
        return database.DeleteMail(userId, messageId, time.GetUtcNow().ToUnixTimeSeconds());
    }
}
