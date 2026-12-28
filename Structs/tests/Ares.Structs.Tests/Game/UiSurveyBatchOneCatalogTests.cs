using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class UiSurveyBatchOneCatalogTests
{
    [Fact]
    public void CatalogHasExpectedPackageAndExportCounts()
    {
        ImmutableArray<UiSurveyBatchOneExportDefinition> exports = UiSurveyBatchOneCatalog.Exports;

        Assert.Equal(6, UiSurveyBatchOneCatalog.PackageCount);
        Assert.Equal(6, exports.Length);
        Assert.Equal(6, exports.Select(static e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(2, exports.Count(static e => e.ClassPath == "/Script/Angelscript.BackendAnnouncementHook"));
        Assert.Equal(4, exports.Count(static e => e.ClassPath == "/Script/Angelscript.BackendAnnouncementTemplateDeclaration"));
        Assert.Equal(6, exports.Count(static e => e.PropertyError is null && e.PropertiesJson is not null));
    }

    [Fact]
    public void SurveyHooksAndTemplatesPreserveExtractedFieldsAndNulls()
    {
        ImmutableArray<UiSurveyBatchOneExportDefinition> exports = UiSurveyBatchOneCatalog.Exports;

        UiSurveyBatchOneExportDefinition playtestHook = Assert.Single(exports, static e => e.ExportName == "DA_PlaytestSurveyAnnouncementHook");
        Assert.Equal("UI.BackendAnnouncement.Hooks.PlaytestSurvey", playtestHook.TagName);
        Assert.Equal("Playtest Survey", playtestHook.DisplayName);
        Assert.False(playtestHook.ShowOnlyOnce);
        Assert.True(playtestHook.ShowMultipleTimesInSession);
        Assert.Null(playtestHook.WidgetClass);

        UiSurveyBatchOneExportDefinition surveyHook = Assert.Single(exports, static e => e.ExportName == "DA_SurveyAnnouncementHook");
        Assert.Equal("UI.BackendAnnouncement.Hooks.Survey", surveyHook.TagName);
        Assert.False(surveyHook.ShowOnlyOnce);
        Assert.Null(surveyHook.ShowMultipleTimesInSession);

        UiSurveyBatchOneExportDefinition controlTemplate = Assert.Single(exports, static e => e.ExportName == "DA_SurveyAnnouncements_Control");
        Assert.Equal("UI.BackendAnnouncement.Templates.Survey.Controller", controlTemplate.TagName);
        Assert.Equal("/Script/Angelscript.PioneerSurveyConfigAnnouncementWidget", controlTemplate.WidgetClass);
        Assert.Null(controlTemplate.ShowOnlyOnce);
    }
}
