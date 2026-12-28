using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked export from <c>/Game/Pioneer/UI/Survey/</c> batch 1 (<c>next-batch-ui-survey-1.json</c>).
/// Absent fields and unresolved import refs remain explicitly <see langword="null"/>.
/// </summary>
public sealed record UiSurveyBatchOneExportDefinition(
    string PackagePath,
    int ExportIndex,
    string ExportName,
    string ClassPath,
    long SerialSize,
    string? PropertyError,
    string? TagName,
    string? DisplayName,
    string? WidgetClass,
    bool? ShowOnlyOnce,
    bool? ShowMultipleTimesInSession,
    string? PropertiesJson);

/// <summary>
/// Catalog of all 6 remaining unextracted <c>/Game/Pioneer/UI/Survey/</c> packages (6 decoded exports; 0 remaining)
/// sourced from <c>next-batch-ui-survey-1.json</c>.
/// </summary>
public static class UiSurveyBatchOneCatalog
{
    /// <summary>Total package count represented in this batch.</summary>
    public const int PackageCount = 6;

    /// <summary>All 6 decoded exports across the 6 extracted <c>/Game/Pioneer/UI/Survey/</c> packages.</summary>
    public static ImmutableArray<UiSurveyBatchOneExportDefinition> Exports { get; } =
    [
        new(
            "/Game/Pioneer/UI/Survey/DA_PlaytestSurveyAnnouncementHook",
            0,
            "DA_PlaytestSurveyAnnouncementHook",
            "/Script/Angelscript.BackendAnnouncementHook",
            201L,
            null,
            "UI.BackendAnnouncement.Hooks.PlaytestSurvey",
            "Playtest Survey",
            null,
            false,
            true,
            "{\"Tag\":{\"TagName\":\"UI.BackendAnnouncement.Hooks.PlaytestSurvey\"},\"bShowOnlyOnce\":false,\"bShowMultipleTimesInSession\":true,\"HookName\":\"Playtest Survey\",\"HookDescription\":\"Hook for a playtest survey, which behaves very much like a regular survey hook, but with the option to also take the survey by interaction from the main menu.\"}"),
        new(
            "/Game/Pioneer/UI/Survey/DA_SurveyAnnouncementHook",
            0,
            "DA_SurveyAnnouncementHook",
            "/Script/Angelscript.BackendAnnouncementHook",
            213L,
            null,
            "UI.BackendAnnouncement.Hooks.Survey",
            "Survey",
            null,
            false,
            null,
            "{\"Tag\":{\"TagName\":\"UI.BackendAnnouncement.Hooks.Survey\"},\"bShowOnlyOnce\":false,\"HookName\":\"Survey\",\"HookDescription\":\"Hook for the survey, usually played after EOR. A control announcement should be provided, and question announcements for the individual questions referenced by the control setup.\"}"),
        new(
            "/Game/Pioneer/UI/Survey/DA_SurveyAnnouncements_Control",
            0,
            "DA_SurveyAnnouncements_Control",
            "/Script/Angelscript.BackendAnnouncementTemplateDeclaration",
            174L,
            null,
            "UI.BackendAnnouncement.Templates.Survey.Controller",
            "Survey Controller",
            "/Script/Angelscript.PioneerSurveyConfigAnnouncementWidget",
            null,
            null,
            "{\"TemplateName\":\"Survey Controller\",\"TemplateDescription\":\"A controller for the survey, delivering the configuration JSON. Temporary measure, let\\u0027s see how long it lasts.\",\"TemplateId\":{\"TagName\":\"UI.BackendAnnouncement.Templates.Survey.Controller\"},\"WidgetClass\":\"/Script/Angelscript.PioneerSurveyConfigAnnouncementWidget\"}"),
        new(
            "/Game/Pioneer/UI/Survey/DA_SurveyAnnouncements_Freetext",
            0,
            "DA_SurveyAnnouncements_Freetext",
            "/Script/Angelscript.BackendAnnouncementTemplateDeclaration",
            103L,
            null,
            "UI.BackendAnnouncement.Templates.Survey.Freetext",
            "Survey Freetext Question",
            "/Game/Pioneer/UI/Survey/WBP_FreetextSurveyQuestion.WBP_FreetextSurveyQuestion_C",
            null,
            null,
            "{\"TemplateName\":\"Survey Freetext Question\",\"TemplateDescription\":\"Survey question with a text field\",\"TemplateId\":{\"TagName\":\"UI.BackendAnnouncement.Templates.Survey.Freetext\"},\"WidgetClass\":\"/Game/Pioneer/UI/Survey/WBP_FreetextSurveyQuestion.WBP_FreetextSurveyQuestion_C\"}"),
        new(
            "/Game/Pioneer/UI/Survey/DA_SurveyAnnouncements_LikertScale",
            0,
            "DA_SurveyAnnouncements_LikertScale",
            "/Script/Angelscript.BackendAnnouncementTemplateDeclaration",
            185L,
            null,
            "UI.BackendAnnouncement.Templates.Survey.LikertScale",
            "Survey Likert Scale Question",
            "/Game/Pioneer/UI/Survey/WBP_LikertScaleSurveyQuestion.WBP_LikertScaleSurveyQuestion_C",
            null,
            null,
            "{\"TemplateName\":\"Survey Likert Scale Question\",\"TemplateDescription\":\"\\\"On a scale of 1 to 5\\\" type questions (called Likert Scale - using this name to not collide with the old setup)\",\"TemplateId\":{\"TagName\":\"UI.BackendAnnouncement.Templates.Survey.LikertScale\"},\"WidgetClass\":\"/Game/Pioneer/UI/Survey/WBP_LikertScaleSurveyQuestion.WBP_LikertScaleSurveyQuestion_C\"}"),
        new(
            "/Game/Pioneer/UI/Survey/DA_SurveyAnnouncements_MultipleChoice",
            0,
            "DA_SurveyAnnouncements_MultipleChoice",
            "/Script/Angelscript.BackendAnnouncementTemplateDeclaration",
            115L,
            null,
            "UI.BackendAnnouncement.Templates.Survey.MultipleChoice",
            "Survey Multiple Choice Question",
            "/Game/Pioneer/UI/Survey/WBP_MultipleChoiceSurveyQuestion.WBP_MultipleChoiceSurveyQuestion_C",
            null,
            null,
            "{\"TemplateName\":\"Survey Multiple Choice Question\",\"TemplateDescription\":\"\\\"Select all that apply\\\" type questions\",\"TemplateId\":{\"TagName\":\"UI.BackendAnnouncement.Templates.Survey.MultipleChoice\"},\"WidgetClass\":\"/Game/Pioneer/UI/Survey/WBP_MultipleChoiceSurveyQuestion.WBP_MultipleChoiceSurveyQuestion_C\"}")
    ];
}
