using Ares.Structs.Core;

namespace Ares.Structs.Net.GameplayTags;

/// <summary>
/// Where the game declares its gameplay tags and its tag settings in its config files, the sources of its network tag
/// list (<see cref="GameplayTagNetwork"/>).
/// </summary>
public static class GameplayTagConfig
{
    /// <summary>The project's tag settings file, relative to the game's install folder.</summary>
    public const string SettingsFile = GameBuild.ProjectName + "/Config/DefaultGameplayTags.ini";

    /// <summary>
    /// The folder segment of the tag list files: the engine reads every <c>.ini</c> file in the project's and each
    /// plugin's <c>Config/Tags</c> folder.
    /// </summary>
    public const string TagFolder = "/Config/Tags/";

    /// <summary>Extension of a tag list file.</summary>
    public const string TagFileExtension = ".ini";

    /// <summary>The section of the tag settings in <see cref="SettingsFile"/>.</summary>
    public const string SettingsSection = "/Script/GameplayTags.GameplayTagsSettings";

    /// <summary>The section of a tag list file.</summary>
    public const string ListSection = "/Script/GameplayTags.GameplayTagsList";

    /// <summary>The array of declared tags, in both sections: each element a struct literal with a <see cref="TagMember"/>.</summary>
    public const string TagListKey = "GameplayTagList";

    /// <summary>The member of a declared tag holding its name.</summary>
    public const string TagMember = "Tag";

    /// <summary>The setting that makes the engine read tags from config files (default on).</summary>
    public const string ImportTagsFromConfigKey = "ImportTagsFromConfig";

    /// <summary>The setting that makes the engine send tags by network index (default off).</summary>
    public const string FastReplicationKey = "FastReplication";

    /// <summary>The array of tags the engine puts first in the network tag list.</summary>
    public const string CommonlyReplicatedTagsKey = "CommonlyReplicatedTags";

    /// <summary>The array of data tables that declare more tags.</summary>
    public const string TagTableListKey = "GameplayTagTableList";

    /// <summary>The array of restricted tag files that declare more tags.</summary>
    public const string RestrictedConfigFilesKey = "RestrictedConfigFiles";
}
