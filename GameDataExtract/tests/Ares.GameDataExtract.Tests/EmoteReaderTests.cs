using Ares.Common.GameData;
using Ares.GameDataExtract.Characters;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Registry;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Characters;

namespace Ares.GameDataExtract.Tests;

/// <summary>How an emote data asset's stored members and the script defaults make an emote, and how default lists resolve.</summary>
public sealed class EmoteReaderTests
{
    private static readonly RegistryAsset s_asset = new("/Game/Emotes", "/Game/Emotes/DA_Emote_Wave", "DA_Emote_Wave", "/Script/Angelscript.EmoteDataAsset", 0, 0);
    private static readonly string[] s_tags = ["CharacterExpression.ItemType.Action.Emote"];

    [Fact]
    public void Members_a_data_asset_does_not_store_take_the_script_defaults()
    {
        EmoteDefinition emote = EmoteReader.Definition(s_asset, 7, Block(new Dictionary<string, object>()), (_, _) => null);

        Assert.Equal((7L, "DA_Emote_Wave", "/Game/Emotes/DA_Emote_Wave.DA_Emote_Wave"), (emote.AssetId, emote.TechnicalName, emote.ObjectPath));
        Assert.Equal(new EmoteAnimation(null, null, null, null, EmoteDefaults.Looping, EmoteDefaults.Fullbody), emote.Animation);
        Assert.Equal(
            (EmoteDefaults.HighestAllowedLocoMode, EmoteDefaults.AllowInCrouch, EmoteDefaults.Synced, EmoteDefaults.BlockShooting, EmoteDefaults.HasDuration,
                EmoteDefaults.Duration, EmoteDefaults.CanBeCanceled, EmoteDefaults.DialogueDelay, EmoteDefaults.AlwaysLoud, EmoteDefaults.AlwaysSubtle),
            (emote.HighestAllowedLocoMode, emote.AllowInCrouch, emote.Synced, emote.BlockShooting, emote.HasDuration, emote.Duration, emote.CanBeCanceled,
                emote.DialogueDelay, emote.AlwaysLoud, emote.AlwaysSubtle));
        Assert.Equal((null, null, null, null), (emote.EmoteType, emote.GameplayCue, emote.EffectClass, emote.DialogueTag));
        Assert.Empty(emote.Tags);
    }

    [Fact]
    public void Stored_members_override_the_defaults_and_object_members_resolve_through_the_package()
    {
        PropertyBag animation = Block(new Dictionary<string, object>
        {
            ["AnimSequence"] = new ObjectReference(-1),
            ["AnimTag"] = Tag("Animation.Emote.Fullbody"),
            ["bLooping"] = true,
            ["bIsFullbody"] = true,
        });
        PropertyBag values = Block(new Dictionary<string, object>
        {
            ["EmoteType"] = Tag("EmoteType.Greet"),
            ["HighestAllowedLocoMode"] = (byte)EmoteLocoMode.Running,
            ["bAllowInCrouch"] = false,
            ["Duration"] = 2.5f,
            ["DialogueTag"] = Tag("DialogueBucket.Any.Wave"),
            ["DialogueDelay"] = 0.25,
            ["GameplayCue"] = Tag(CookedPackage.NoneName),
            ["AnimationData"] = animation,
            ["Tags"] = s_tags,
        });

        EmoteDefinition emote = EmoteReader.Definition(s_asset, 7, values,
            (block, member) => block.Get(member, new ObjectReference(0)).IsNull ? null : $"/Game/Anims/{member}");

        Assert.Equal(new EmoteAnimation(null, null, "/Game/Anims/AnimSequence", "Animation.Emote.Fullbody", true, true), emote.Animation);
        Assert.Equal((EmoteLocoMode.Running, false, 2.5, 0.25), (emote.HighestAllowedLocoMode, emote.AllowInCrouch, emote.Duration, emote.DialogueDelay));
        Assert.Equal(("EmoteType.Greet", "DialogueBucket.Any.Wave", null), (emote.EmoteType, emote.DialogueTag, emote.GameplayCue));
        Assert.Equal(["CharacterExpression.ItemType.Action.Emote"], emote.Tags);
        Assert.Throws<InvalidDataException>(() => EmoteReader.Definition(s_asset, 7, Block(new Dictionary<string, object> { ["HighestAllowedLocoMode"] = (byte)4 }), (_, _) => null));
    }

    [Fact]
    public void Default_lists_keep_their_order_and_refuse_paths_that_are_not_emotes()
    {
        Dictionary<string, long> byPath = new(StringComparer.Ordinal) { ["/Game/E/DA_A.DA_A"] = 1, ["/Game/E/DA_B.DA_B"] = 2 };

        Assert.Equal([2L, 1, 2], EmoteReader.DefaultList([Path("DA_B"), Path("DA_A"), Path("DA_B")], byPath, "DefaultEmotes"));
        Assert.Empty(EmoteReader.DefaultList([], byPath, "DefaultEmotes"));
        Assert.Throws<InvalidDataException>(() => EmoteReader.DefaultList([Path("DA_C")], byPath, "DefaultEmotes"));
        Assert.Throws<InvalidDataException>(() => EmoteReader.DefaultList([SoftObjectPath.Null], byPath, "DefaultEmotes"));
    }

    private static SoftObjectPath Path(string name) => new($"/Game/E/{name}", name, "");

    private static PropertyBag Tag(string name) => new(EngineStructs.GameplayTag, new Dictionary<string, object> { ["TagName"] = name });

    private static PropertyBag Block(Dictionary<string, object> values) => new(new StructSchema(CookedPackage.NoneName, []), values);
}
