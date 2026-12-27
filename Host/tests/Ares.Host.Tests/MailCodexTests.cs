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
        const long First = TestDatabase.UserId;
        const long Second = TestDatabase.UserId + 1;

        Assert.True(mail.Send(First, "m1", "system", "Welcome", "Hello raider"));
        Assert.False(mail.Send(First, "m1", "system", "Duplicate", "Ignored"));
        time.Advance(TimeSpan.FromMinutes(5));
        Assert.True(mail.Send(First, "m2", "trader", "Drop", "Supplies ready"));
        Assert.True(mail.Send(Second, "m1", "system", "Other", "Other player"));

        IReadOnlyList<MailMessageRecord> inbox = mail.Messages(First);
        Assert.Equal(["m2", "m1"], inbox.Select(message => message.MessageId));
        Assert.Equal("Welcome", inbox[1].Subject);
        Assert.Null(inbox[0].ReadAt);
        Assert.Null(inbox[0].ClaimedAt);
        Assert.Null(inbox[0].DeletedAt);

        Assert.True(mail.MarkRead(First, "m2"));
        Assert.False(mail.MarkRead(First, "m2"));
        Assert.True(mail.MarkClaimed(First, "m2"));
        Assert.False(mail.MarkClaimed(First, "m2"));

        Assert.True(mail.Delete(First, "m2"));
        Assert.False(mail.Delete(First, "m2"));
        Assert.False(mail.MarkRead(First, "m2"));
        Assert.False(mail.MarkClaimed(First, "m2"));

        Assert.Equal(["m1"], mail.Messages(First).Select(message => message.MessageId));
        Assert.Equal(["m2", "m1"], mail.Messages(First, includeDeleted: true).Select(message => message.MessageId));
        Assert.Equal(["m1"], mail.Messages(Second).Select(message => message.MessageId));

        database.Store.DeleteAccount(First);
        Assert.Empty(mail.Messages(First, includeDeleted: true));
        Assert.Equal(["m1"], mail.Messages(Second).Select(message => message.MessageId));
    }

    [Fact]
    public void Codex_supports_idempotent_unlock_ordering_isolation_and_account_deletion()
    {
        using TestDatabase database = new();
        ManualTime time = new(new DateTimeOffset(2026, 12, 27, 12, 0, 0, TimeSpan.Zero));
        CodexService codex = new(database.Store, time);
        const long First = TestDatabase.UserId;
        const long Second = TestDatabase.UserId + 1;

        Assert.True(codex.Unlock(First, "Codex_ARC_Wasp"));
        Assert.False(codex.Unlock(First, "Codex_ARC_Wasp"));
        time.Advance(TimeSpan.FromMinutes(10));
        Assert.True(codex.Unlock(First, "Codex_ARC_Hornet"));
        Assert.True(codex.Unlock(Second, "Codex_AlcantaraDam"));

        IReadOnlyList<CodexEntryRecord> entries = codex.Entries(First);
        Assert.Equal(["Codex_ARC_Wasp", "Codex_ARC_Hornet"], entries.Select(entry => entry.EntryId));
        Assert.True(entries[0].UnlockedAt < entries[1].UnlockedAt);
        Assert.Equal(["Codex_AlcantaraDam"], codex.Entries(Second).Select(entry => entry.EntryId));

        database.Store.DeleteAccount(First);
        Assert.Empty(codex.Entries(First));
        Assert.Equal(["Codex_AlcantaraDam"], codex.Entries(Second).Select(entry => entry.EntryId));
    }

    private sealed class ManualTime(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;

        public void Advance(TimeSpan by) => now = now.Add(by);
    }
}
