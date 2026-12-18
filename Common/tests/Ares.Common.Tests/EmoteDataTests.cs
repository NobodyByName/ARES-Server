using System.Text.Json;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Structs.Game.Characters;

namespace Ares.Common.Tests;

/// <summary>
/// The emote table: its JSON form and checks on made-up data, and the extracted emotes and default lists
/// (<see cref="RealGameData.DirectoryVariable"/>).
/// </summary>
public sealed class EmoteDataTests
{
    [Fact]
    public void The_emote_table_reads_back_from_its_json_and_resolves_its_default_lists()
    {
        EmoteTable table = new SyntheticGameData().BuildContent().Emotes;

        string json = JsonSerializer.Serialize(table, GameDataJsonContext.Default.EmoteTable);
        EmoteTable read = JsonSerializer.Deserialize(json, GameDataJsonContext.Default.EmoteTable)!;
        EmoteCatalog emotes = GameDataSet.Create(new SyntheticGameData().BuildContent() with { Emotes = read }).Emotes;

        Assert.Equal(json, JsonSerializer.Serialize(read, GameDataJsonContext.Default.EmoteTable));
        Assert.Equal(["DA_Emote_Synthetic_Wave", "DA_Emote_Synthetic_Bow"], emotes.DefaultEmotes.Select(emote => emote.TechnicalName));
        Assert.Equal(["DA_Emote_Synthetic_Bow", null, "DA_Emote_Synthetic_Wave"], emotes.DefaultWheel.Select(emote => emote?.TechnicalName));
        Assert.Empty(emotes.DefaultSelfieEmotes);
        Assert.Same(emotes.ByName["DA_Emote_Synthetic_Wave"], emotes.Find(8_000_002));
        Assert.Null(emotes.Find(1));
    }

    [Theory]
    [InlineData("order")]
    [InlineData("asset id")]
    [InlineData("animation")]
    [InlineData("duration")]
    [InlineData("loco mode")]
    [InlineData("default list")]
    [InlineData("empty default list")]
    [InlineData("wheel")]
    public void Emote_tables_out_of_order_out_of_range_or_naming_unknown_emotes_are_refused(string fault)
    {
        EmoteTable table = new SyntheticGameData().BuildContent().Emotes;
        EmoteDefinition first = table.Emotes[0];
        EmoteTable broken = fault switch
        {
            "order" => table with { Emotes = [.. table.Emotes.Reverse()] },
            "asset id" => table with { Emotes = [first with { AssetId = 0 }, table.Emotes[1]] },
            "animation" => table with { Emotes = [first with { Animation = first.Animation with { AnimSequence = null } }, table.Emotes[1]] },
            "duration" => table with { Emotes = [first with { Duration = double.NaN }, table.Emotes[1]] },
            "loco mode" => table with { Emotes = [first with { HighestAllowedLocoMode = (EmoteLocoMode)4 }, table.Emotes[1]] },
            "default list" => table with { DefaultSelfieEmotes = [1] },
            "empty default list" => table with { DefaultEmotes = [] },
            _ => table with { DefaultWheel = [first.AssetId, 1] },
        };

        GameDataException error = Assert.Throws<GameDataException>(() => new SyntheticGameData().With(content => content with { Emotes = broken }).Build());

        Assert.Contains(GameTables.Emotes, error.Message, StringComparison.Ordinal);
    }

    [RealDataFact]
    public void The_extracted_raider_falls_back_to_its_cooked_emote_list_and_wheel()
    {
        EmoteCatalog emotes = RealGameData.Data.Emotes;

        Assert.Equal(PlayerClasses.Pawn.Class, emotes.CharacterClass);
        Assert.Equal(73, emotes.All.Length);
        Assert.Equal(["Greet", "Yes", "No", "Thank", "Sorry", "Dance", "TeamUp", "DontShoot"], emotes.DefaultEmotes.Select(Short));
        Assert.Equal(["Camera_Wave", "Camera_Peace", "Camera_Heart"], emotes.DefaultSelfieEmotes.Select(Short));
        Assert.Equal(["DontShoot", "Sorry", "No", "Dance_01", "TeamUp", "Greet", "Yes", "Thank"], emotes.DefaultWheel.Select(emote => Short(emote!)));
    }

    [RealDataFact]
    public void The_extracted_emotes_hold_their_cooked_values_over_the_script_defaults()
    {
        EmoteDefinition greet = RealGameData.Data.Emotes.ByName["DA_Emote_Greet"];
        EmoteDefinition dance = RealGameData.Data.Emotes.ByName["DA_Emote_Dance_01"];

        Assert.Equal(1961280641, greet.AssetId);
        Assert.Equal("/Game/Pioneer/Items/Emotes/Greet/DA_Emote_Greet.DA_Emote_Greet", greet.ObjectPath);
        Assert.Equal(("EmoteType.Greet", "DialogueBucket.Any.EmoteGreet"), (greet.EmoteType, greet.DialogueTag));
        Assert.Equal(
            new EmoteAnimation(null, null, "/Game/Pioneer/Characters/Avatar/Animations/AnimationDatabase/NewEmotes/HM_Emote_A_UA_Greet_00.HM_Emote_A_UA_Greet_00",
                "Animation.Emote.Upperbody.Greet", false, false),
            greet.Animation);
        Assert.Equal((EmoteLocoMode.Sprinting, true, false, true, 1.9, true), (greet.HighestAllowedLocoMode, greet.AllowInCrouch, greet.BlockShooting, greet.HasDuration, greet.Duration, greet.CanBeCanceled));
        Assert.Equal((EmoteLocoMode.Still, false, 0.0, true, true), (dance.HighestAllowedLocoMode, dance.AllowInCrouch, dance.Duration, dance.Animation.Looping, dance.Animation.Fullbody));
        Assert.All(RealGameData.Data.Emotes.All, emote => Assert.Contains("CharacterExpression.ItemType.Action.Emote", emote.Tags));
    }

    private static string Short(EmoteDefinition emote) => emote.TechnicalName["DA_Emote_".Length..];
}
