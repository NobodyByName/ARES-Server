using Ares.Structs.Game;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Tests.Game;

public sealed class WorldDataTests
{
    private static ReplicationCatalog Catalog => GameReplication.Catalog;

    [Fact]
    public void Map_classes_have_replication_schemas()
    {
        Assert.True(Catalog.IsA(PlayerClasses.Pawn.Class, ClassPaths.Pawn));
        Assert.True(Catalog.IsA(PlayerClasses.PlayerController.Class, ClassPaths.PlayerController));
        Assert.True(Catalog.IsA(PlayerClasses.PlayerState.Class, ClassPaths.PlayerState));
        Assert.True(Catalog.IsA(MapWorldClasses.WorldDataLayers, ClassPaths.Actor));
        Assert.All(RaidProtocol.GlobalActors, actor => Assert.True(Catalog.IsA(actor.Class, ClassPaths.Actor), actor.Name));
    }

    [Theory]
    [InlineData("Socket.Loot", true)]
    [InlineData("Socket.Loot.Console", true)]
    [InlineData("socket.loot.nature.pine", true)]
    [InlineData("Socket.LootContainer.Tech", false)]
    [InlineData("Socket.LootOptions.EnablePhysics", false)]
    [InlineData("Socket", false)]
    public void Loose_item_tags_are_the_loot_tag_and_the_tags_below_it(string tag, bool loose)
    {
        Assert.Equal(loose, LooseItemTags.IsLooseItemTag(tag));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(22.4, 0)]
    [InlineData(22.5, 22.5)]
    [InlineData(165.99, 157.5)]
    [InlineData(-13, 337.5)]
    [InlineData(-360, 0)]
    [InlineData(725, 0)]
    public void The_Frigate_takes_the_last_of_its_headings_up_to_the_places(double yaw, double heading)
    {
        Assert.Equal(heading, FrigatePose.Heading(yaw, FrigatePose.DefaultHeadings));
    }

    [Fact]
    public void Ladders_climb_whole_cycles_and_end_below_their_top()
    {
        Assert.True(Catalog.IsA(LadderLogic.ActorClass, ClassPaths.Actor));
        Assert.True(Catalog.IsA(LadderLogic.InteractionClass, ClassPaths.SceneComponent));

        // 973.67 holds seven 132 cm cycles (924); the climb ends 100 cm below that.
        Assert.Equal(824.0, LadderLogic.LadderHeight(973.6699018106374, LadderLogic.CycleHeight, LadderLogic.EndInteractionDistance), 9);
        Assert.Equal(956.0, LadderLogic.LadderHeight(1056.0, LadderLogic.CycleHeight, LadderLogic.EndInteractionDistance));
        Assert.Throws<ArgumentOutOfRangeException>(() => LadderLogic.LadderHeight(500.0, 0.0, 100.0));
    }

    [Fact]
    public void Hud_is_a_reference_class_with_its_export_checksum()
    {
        Assert.True(Catalog.IsA(PlayerClasses.Hud, ClassPaths.Hud));
        Assert.Equal(PlayerClasses.HudExportChecksum, Catalog.ReferenceClasses[PlayerClasses.Hud].ExportChecksum);
    }

    [Fact]
    public void Door_state_packs_like_the_door_script()
    {
        DoorState state = new(DoorOpenState.Closing, DoorSealState.Sealed, DoorLockState.Unlocked, DoorPowerState.Powered, DoorSwingDirection.Reverse);

        Assert.Equal(0b01_010_010_001_011, state.Pack());
        Assert.Equal(state, DoorState.Unpack(state.Pack()));
        Assert.Equal(new DoorState(DoorOpenState.Closed, DoorSealState.Uninitialized, DoorLockState.Uninitialized, DoorPowerState.Uninitialized, DoorSwingDirection.Forward), DoorState.Unpack(0));
    }

    [Fact]
    public void Door_classes_and_interaction_state_match_the_schema()
    {
        Assert.True(Catalog.IsA(DoorClasses.ActorClass, ClassPaths.Actor));
        Assert.True(Catalog.Classes.ContainsKey(DoorClasses.InteractionClass));
        Assert.Equal(Enum.GetNames<CurrentInteractionState>(), DoorClasses.InteractionState.Names);
        Assert.Equal(DoorClasses.InteractionState.Names.Count, DoorClasses.InteractionState.MaxValue);
        Assert.Equal(EnumPaths.ECurrentInteractionState, DoorClasses.InteractionState.Path);
    }

    [Fact]
    public void Extraction_point_classes_are_listed_by_kind()
    {
        Assert.Equal(Enum.GetValues<ExtractionPointKind>(), ExtractionClasses.All.Select(type => type.Kind));
        Assert.All(ExtractionClasses.All, type => Assert.Same(type, ExtractionClasses.Of(type.Kind)));
        ExtractionPointClass metro = ExtractionClasses.Of(ExtractionPointKind.Metro);
        Assert.Equal(new ArchetypeClass($"{metro.Package}.BP_SalvageExtractionPoint_Metro_C", $"{metro.Package}.Default__BP_SalvageExtractionPoint_Metro_C"), metro.Blueprint);
        Assert.All(ExtractionClasses.All, type => Assert.Contains(type.Buttons, button => button.Role == ExtractionButtonRole.Summon));
        Assert.All(ExtractionClasses.All, type => Assert.True(GameReplication.Catalog.Classes.ContainsKey(type.ActorClass)));
    }

    [Fact]
    public void A_downed_character_may_use_door_buttons_extraction_calls_and_descents_and_hatches_only()
    {
        Assert.True(DownedInteractable.Allows(HatchClasses.ActorClass, HatchClasses.UnlockComponent));
        Assert.True(DownedInteractable.Allows(HatchClasses.ActorClass, HatchClasses.ExtractionComponent));
        Assert.All(DoorClasses.InteractionComponents, component => Assert.True(DownedInteractable.Allows(DoorClasses.ActorClass, component)));
        Assert.True(DownedInteractable.Allows(DoorClasses.ActorClass, DoorClasses.UnlockInteractionComponent));
        Assert.False(DownedInteractable.Allows(DoorClasses.ActorClass, DoorClasses.BreachInteractionComponent));
        Assert.All(ExtractionClasses.All, type => Assert.All(type.Buttons, button =>
            Assert.Equal(button.Role != ExtractionButtonRole.Repair, DownedInteractable.Allows(type.ActorClass, button.Component))));
        Assert.All(ExtractionClasses.All, type => Assert.False(DownedInteractable.Allows(type.ActorClass, DoorClasses.UnlockInteractionComponent)));
        Assert.False(DownedInteractable.Allows(LadderLogic.ActorClass, LadderParameters.TopEntryInteraction));
    }

    [Fact]
    public void Practice_range_constants_and_round_defaults_are_separate_from_raid_maps()
    {
        Assert.DoesNotContain(GameNames.Maps.PracticeRange, GameNames.Maps.All);
        Assert.Equal("PracticeRangeArray", GameNames.Maps.PracticeRange);
        Assert.Equal("Online.Location.PracticeRange", GameNames.Maps.PracticeRangeLocationTag);
        Assert.Equal(-73707639, GameNames.Maps.PracticeRangeAssetId);
        Assert.Equal("APioneerGameModePracticeRangeArray", ScriptWiring.PracticeRangeGameMode);
        Assert.Equal("APioneerGameStatePracticeRange", ScriptWiring.PracticeRangeGameState);
        Assert.Equal([RoundConfigurationAssets.Default], RoundConfigurationAssets.Regular);
        Assert.Equal("/Game/Pioneer/GameMode/RoundConfiguration/DA_RoundConfiguration_PracticeRange_Default", RoundConfigurationAssets.PracticeRangeDefault);
        Assert.Equal(458186435, PracticeRangeRoundDefaults.AssetId);
        Assert.Equal(5100, PracticeRangeRoundDefaults.MaxSessionLength);
        Assert.Equal(95, PracticeRangeRoundDefaults.GracePeriod);
        Assert.Equal(900, PracticeRangeRoundDefaults.FirstExtractionShutdown);
        Assert.Equal(4500, PracticeRangeRoundDefaults.LateJoinSeconds);
        Assert.Equal(1, PracticeRangeRoundDefaults.ArcBudgetFactor);
    }

    [Fact]
    public void Practice_range_extraction_and_turret_constants_match_extracted_assets()
    {
        ExtractionPointClass practiceMetro = ExtractionClasses.Of(ExtractionPointKind.MetroPracticeRange);
        Assert.Equal(new ArchetypeClass(
            "/Game/Pioneer/Core/GameModes/Scavenge/BP_SalvageExtractionPoint_MetroPracticeRange.BP_SalvageExtractionPoint_MetroPracticeRange_C",
            "/Game/Pioneer/Core/GameModes/Scavenge/BP_SalvageExtractionPoint_MetroPracticeRange.Default__BP_SalvageExtractionPoint_MetroPracticeRange_C"), practiceMetro.Blueprint);
        Assert.Equal(ClassPaths.SalvageExtractionPointMetro, practiceMetro.ActorClass);
        Assert.Equal(ScriptWiring.MetroExtractionType, practiceMetro.ExtractionType);
        Assert.Contains(practiceMetro.Buttons, button => button.Component == "MetroSummonInteraction_A" && button.Role == ExtractionButtonRole.Summon);
        Assert.Contains(practiceMetro.Buttons, button => button.Component == "MetroSummonInteraction_B" && button.Role == ExtractionButtonRole.Summon);
        Assert.Contains(practiceMetro.Buttons, button => button.Component == "DepartureInteraction_A" && button.Role == ExtractionButtonRole.Descend);
        Assert.Contains(practiceMetro.Buttons, button => button.Component == "DepartureInteraction_B" && button.Role == ExtractionButtonRole.Descend);

        Assert.Equal("ID_EXTRACTIONPOINTS_BACK_TO_SPERANZA", PracticeRangeExtractionDefaults.TitleTextKey);
        Assert.Equal(15, PracticeRangeExtractionDefaults.DefaultTimeToExtractReadySeconds);
        Assert.Equal("DialogueBucketParameter.Extraction.Metro.PracticeRange", PracticeRangeExtractionDefaults.DialogueTag);
        Assert.Equal(5, PracticeRangeExtractionDefaults.DepartureHoldSeconds);
        Assert.Equal(1, PracticeRangeExtractionDefaults.DepartureAlignmentSeconds);
        Assert.Equal("Interaction.Semantic.Extraction.Metro", PracticeRangeExtractionDefaults.DepartureSemanticTag);

        Assert.Equal("/Game/Pioneer/Maps/PracticeRangeArray/BP_PracticeRangeTurret", PracticeRangeTurretClass.Package);
        Assert.Equal("RespawnInteraction", PracticeRangeTurretClass.RespawnInteractionComponent);
        Assert.Equal("ID_INGAMEINTERACTIONS_DEPLOY", PracticeRangeTurretClass.RespawnPromptTextKey);
    }
}
