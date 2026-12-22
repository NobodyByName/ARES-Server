using Ares.GameDataExtract.Profiles;

namespace Ares.GameDataExtract.Tests;

public sealed class GameplayTagReaderTests
{
    internal const string Settings = """
        [/Script/GameplayTags.GameplayTagsSettings]
        ImportTagsFromConfig=True
        FastReplication=True
        NetIndexFirstBitSegment=16
        +GameplayTagRedirects=(OldTagName="Ability.Old",NewTagName="Ability.Emote")
        +GameplayTagList=(Tag="Ability.Emote",DevComment="")
        +GameplayTagList=(Tag="GameplayCue.Damage.Bullet",DevComment="Bullet hit, with a comma")
        +GameplayTagList=(Tag="Ability.Removed",DevComment="")
        -GameplayTagList=(Tag="Ability.Removed",DevComment="")

        [/Script/GameplayTags.GameplayTagsList]
        +GameplayTagList=(Tag="Other.Section",DevComment="")
        """;

    internal const string TagFile = """
        [/Script/GameplayTags.GameplayTagsList]
        GameplayTagList=(Tag="Animation.Emote.Upperbody",DevComment="")
        GameplayTagList=(Tag="GameplayCue.Damage.Poison",DevComment="")
        GameplayTagList=(Tag="ability.emote.Angry",DevComment="")
        """;

    [Fact]
    public void The_list_holds_the_settings_and_tag_file_tags_in_network_order()
    {
        IReadOnlyList<string> tags = GameplayTagReader.Parse([], Settings, [("PioneerGame/Config/Tags/AnimationTags.ini", TagFile)]);

        Assert.Equal(
            ["Ability", "Ability.Emote", "ability.emote.Angry", "Animation", "Animation.Emote", "Animation.Emote.Upperbody", "GameplayCue", "GameplayCue.Damage",
                "GameplayCue.Damage.Bullet", "GameplayCue.Damage.Poison"],
            tags);
    }

    [Fact]
    public void Native_tags_and_their_parents_are_numbered_with_the_config_tags()
    {
        IReadOnlyList<string> tags = GameplayTagReader.Parse(["Enhanced.Default", "GameplayCue.Damage.Cold", "ability.EMOTE"],
            Settings, [("PioneerGame/Config/Tags/AnimationTags.ini", TagFile)]);

        Assert.Equal(
            ["ability", "ability.EMOTE", "ability.emote.Angry", "Animation", "Animation.Emote", "Animation.Emote.Upperbody", "Enhanced", "Enhanced.Default",
                "GameplayCue", "GameplayCue.Damage", "GameplayCue.Damage.Bullet", "GameplayCue.Damage.Cold", "GameplayCue.Damage.Poison"],
            tags);
    }

    [Fact]
    public void Commonly_replicated_tags_come_first()
    {
        IReadOnlyList<string> tags = GameplayTagReader.Parse([], Settings.Replace("NetIndexFirstBitSegment=16", "+CommonlyReplicatedTags=GameplayCue.Damage.Bullet", StringComparison.Ordinal), []);

        Assert.Equal(["GameplayCue.Damage.Bullet", "Ability.Emote", "GameplayCue", "GameplayCue.Damage", "Ability"], tags);
    }

    [Theory]
    [InlineData("FastReplication=False")]
    [InlineData("ImportTagsFromConfig=False")]
    [InlineData("+GameplayTagTableList=/Game/Tags/DT_Tags.DT_Tags")]
    [InlineData("+RestrictedConfigFiles=(RestrictedConfigName=\"Restricted.ini\")")]
    [InlineData("+GameplayTagList=(DevComment=\"no tag\")")]
    public void Unsupported_or_malformed_settings_are_refused(string line)
    {
        Assert.Throws<InvalidDataException>(() => GameplayTagReader.Parse(["Native.Tag"], Settings.Replace("[/Script/GameplayTags.GameplayTagsList]", "", StringComparison.Ordinal)
            .Replace("NetIndexFirstBitSegment=16", line, StringComparison.Ordinal), []));
    }

    [Fact]
    public void Only_ini_files_directly_in_a_tags_folder_are_tag_files()
    {
        Assert.True(GameplayTagReader.IsTagFile("PioneerGame/Config/Tags/UITags.ini"));
        Assert.True(GameplayTagReader.IsTagFile("RemappedPlugins/AIScript/Config/Tags/MLTags.ini"));
        Assert.False(GameplayTagReader.IsTagFile("PioneerGame/Config/Tags/Old/UITags.ini"));
        Assert.False(GameplayTagReader.IsTagFile("PioneerGame/Config/DefaultGameplayTags.ini"));
        Assert.False(GameplayTagReader.IsTagFile("PioneerGame/Config/Tags/README.txt"));
    }
}
