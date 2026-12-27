using Ares.Host.Services.Persistence;
using Ares.Host.Services.Progression;
using Ares.Host.Services.Social;

namespace Ares.Host.Tests;

public sealed class MailCodexTests
{
    [Fact]
    public void Mail_supports_idempotent_send_ordering_read_claim_soft_delete_and_account_isolation()
    {
        using TestDatabase database = new();
        ManualTime time = new(new DateTimeOffset(2026, 12, 27, 12, 0, 0, TimeSpan.Zero));
        MailService mail = new(database.Store, time);
        const long first = TestDatabase.UserId;
        const long second = TestDatabase.UserId + 1;

        Assert.True(mail.Send(first, "m1", "system", "Welcome", "Hello raider"));
        Assert.False(mail.Send(first, "m1", "system", "Duplicate", "Ignored"));
        time.Advance(TimeSpan.FromMinutes(5));
        Assert.True(mail.Send(first, "m2", "trader", "Drop", "Supplies ready"));
        Assert.True(mail.Send(second, "m1", "system", "Other", "Other player"));

        IReadOnlyList<MailMessageRecord> inbox = mail.Messages(first);
        Assert.Equal(["m2", "m1"], inbox.Select(message => message.MessageId));
        Assert.Equal("Welcome", inbox[1].Subject);
        Assert.Null(inbox[0].ReadAt);
        Assert.Null(inbox[0].ClaimedAt);
        Assert.Null(inbox[0].DeletedAt);

        Assert.True(mail.MarkRead(first, "m2"));
        Assert.False(mail.MarkRead(first, "m2"));
        Assert.True(mail.MarkClaimed(first, "m2"));
        Assert.False(mail.MarkClaimed(first, "m2"));

        Assert.True(mail.Delete(first, "m2"));
        Assert.False(mail.Delete(first, "m2"));
        Assert.False(mail.MarkRead(first, "m2"));
        Assert.False(mail.MarkClaimed(first, "m2"));

        Assert.Equal(["m1"], mail.Messages(first).Select(message => message.MessageId));
        Assert.Equal(["m2", "m1"], mail.Messages(first, includeDeleted: true).Select(message => message.MessageId));
        Assert.Equal(["m1"], mail.Messages(second).Select(message => message.MessageId));

        database.Store.DeleteAccount(first);
        Assert.Empty(mail.Messages(first, includeDeleted: true));
        Assert.Equal(["m1"], mail.Messages(second).Select(message => message.MessageId));
    }

    [Fact]
    public void Codex_supports_idempotent_unlock_ordering_isolation_and_account_deletion()
    {
        using TestDatabase database = new();
        ManualTime time = new(new DateTimeOffset(2026, 12, 27, 12, 0, 0, TimeSpan.Zero));
        CodexService codex = new(database.Store, time);
        const long first = TestDatabase.UserId;
        const long second = TestDatabase.UserId + 1;

        Assert.True(codex.Unlock(first, "Codex_ARC_Wasp"));
        Assert.False(codex.Unlock(first, "Codex_ARC_Wasp"));
        time.Advance(TimeSpan.FromMinutes(10));
        Assert.True(codex.Unlock(first, "Codex_ARC_Hornet"));
        Assert.True(codex.Unlock(second, "Codex_AlcantaraDam"));

        IReadOnlyList<CodexEntryRecord> entries = codex.Entries(first);
        Assert.Equal(["Codex_ARC_Wasp", "Codex_ARC_Hornet"], entries.Select(entry => entry.EntryId));
        Assert.True(entries[0].UnlockedAt < entries[1].UnlockedAt);
        Assert.Equal(["Codex_AlcantaraDam"], codex.Entries(second).Select(entry => entry.EntryId));

        database.Store.DeleteAccount(first);
        Assert.Empty(codex.Entries(first));
        Assert.Equal(["Codex_AlcantaraDam"], codex.Entries(second).Select(entry => entry.EntryId));
    }

    private sealed class ManualTime(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;

        public void Advance(TimeSpan by) => now = now.Add(by);
    }
}
