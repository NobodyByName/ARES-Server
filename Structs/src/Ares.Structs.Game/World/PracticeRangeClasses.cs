namespace Ares.Structs.Game.World;

/// <summary>
/// Verified extraction values for <c>PracticeRangeArray</c> (<c>DA_ExtractionPoint_PracticeRange</c>,
/// <c>DA_ExtractionPointSettings_MetroPracticeRange</c>, and <c>BP_SalvageExtractionPoint_MetroPracticeRange</c>).
/// </summary>
public static class PracticeRangeExtractionDefaults
{
    /// <summary>Package path of <c>DA_ExtractionPoint_PracticeRange</c>.</summary>
    public const string DataAsset = "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_PracticeRange";

    /// <summary>String table of <see cref="TitleTextKey"/>.</summary>
    public const string TitleTextTable = "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints";

    /// <summary><c>TitleText</c> string-table key on <c>DA_ExtractionPoint_PracticeRange</c>.</summary>
    public const string TitleTextKey = "ID_EXTRACTIONPOINTS_BACK_TO_SPERANZA";

    /// <summary>Package path of <c>DA_ExtractionPointSettings_MetroPracticeRange</c>.</summary>
    public const string SettingsAsset = "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPointSettings_MetroPracticeRange";

    /// <summary><c>DefaultTimeToExtractReady</c> on <c>DA_ExtractionPointSettings_MetroPracticeRange</c>, in seconds.</summary>
    public const double DefaultTimeToExtractReadySeconds = 15;

    /// <summary><c>DialogueTag</c> on <c>Default__BP_SalvageExtractionPoint_MetroPracticeRange_C</c>.</summary>
    public const string DialogueTag = "DialogueBucketParameter.Extraction.Metro.PracticeRange";

    /// <summary><c>HoldDuration</c> on <c>DepartureInteraction_A/B</c>, in seconds.</summary>
    public const double DepartureHoldSeconds = 5;

    /// <summary><c>AlignmentTime</c> on <c>DepartureInteraction_A/B</c>, in seconds.</summary>
    public const double DepartureAlignmentSeconds = 1;

    /// <summary>Semantic interaction tag on <c>DepartureInteraction_A/B</c>.</summary>
    public const string DepartureSemanticTag = "Interaction.Semantic.Extraction.Metro";
}

/// <summary>
/// Verified interaction values for <c>BP_PracticeRangeTurret</c>.
/// </summary>
public static class PracticeRangeTurretClass
{
    /// <summary>Package path of <c>BP_PracticeRangeTurret</c>.</summary>
    public const string Package = "/Game/Pioneer/Maps/PracticeRangeArray/BP_PracticeRangeTurret";

    /// <summary>Component name of the turret's respawn interaction.</summary>
    public const string RespawnInteractionComponent = "RespawnInteraction";

    /// <summary>String table of <see cref="RespawnPromptTextKey"/>.</summary>
    public const string RespawnPromptTextTable = "/Game/Pioneer/UI/Localization/ST_IngameInteractions.ST_IngameInteractions";

    /// <summary><c>PromptText</c> string-table key on <c>RespawnInteraction</c>.</summary>
    public const string RespawnPromptTextKey = "ID_INGAMEINTERACTIONS_DEPLOY";
}
