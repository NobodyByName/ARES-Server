using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class UiBackendAnnouncementBatchOneCatalogTests
{
    [Fact]
    public void HookEntries_MatchExtractedCountsAndOptionalFlags()
    {
        IReadOnlyList<UiBackendAnnouncementBatchOneHookEntry> hooks = UiBackendAnnouncementBatchOneCatalog.HookEntries;
        Assert.Equal(10, hooks.Count);
        Assert.Equal(10, hooks.Select(h => h.Tag).Distinct(StringComparer.Ordinal).Count());
        Assert.All(hooks, h =>
        {
            Assert.StartsWith("/Game/Pioneer/UI/BackendAnnouncement/Configuration/", h.PackagePath, StringComparison.Ordinal);
            Assert.Equal("ScriptImport:2fcec45d6630ed19", h.ExportClass);
        });

        Assert.Equal(4, hooks.Count(h => h.ShowOnlyOnce is null && h.ShowMultipleTimesInSession is null));
        Assert.Equal(3, hooks.Count(h => h.ShowOnlyOnce == false && h.ShowMultipleTimesInSession is null));
        Assert.Equal(3, hooks.Count(h => h.ShowOnlyOnce == false && h.ShowMultipleTimesInSession == true));

        UiBackendAnnouncementBatchOneHookEntry onboarding = Assert.Single(hooks, h => h.ExportName == "DA_BackendAnnouncementHook_OnboardingNPS");
        Assert.Equal("UI.BackendAnnouncement.Hooks.EnteringFrontendOnboardingNPS", onboarding.Tag);
    }

    [Fact]
    public void TemplateEntries_MatchExtractedCountsAndVerbatimNames()
    {
        IReadOnlyList<UiBackendAnnouncementBatchOneTemplateEntry> templates = UiBackendAnnouncementBatchOneCatalog.TemplateEntries;
        Assert.Equal(8, templates.Count);
        Assert.Equal(8, templates.Select(t => t.TemplateIdTag).Distinct(StringComparer.Ordinal).Count());
        Assert.All(templates, t =>
        {
            Assert.StartsWith("/Game/Pioneer/UI/BackendAnnouncement/Configuration/", t.PackagePath, StringComparison.Ordinal);
            Assert.Equal("ScriptImport:304495fbd2b74f7a", t.ExportClass);
        });

        UiBackendAnnouncementBatchOneTemplateEntry takeover = Assert.Single(templates, t => t.TemplateIdTag == "UI.BackendAnnouncement.Templates.TakeoverFullscreen.01");
        Assert.Equal("DA_BackendAnnouncement_TakeoverFullscreen_01", takeover.ExportName);
        Assert.EndsWith("DA_BackendAnnouncementTemplate_TakeoverFullscreen_01", takeover.PackagePath, StringComparison.Ordinal);

        Assert.Equal(2, templates.Count(t => t.WidgetClassPackageName == "/Script/Angelscript"));
        Assert.Equal(2, templates.Count(t => t.WidgetClassAssetName == "WBP_NPSExtendedBackendAnnouncementWidget_C"));
    }
}
