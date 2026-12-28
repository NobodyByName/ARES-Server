using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Loot;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies the extracted world loot container definitions and that unread or inherited fields remain null.</summary>
public sealed class WorldLootContainersTests
{
    [Fact]
    public void All_contains_all_eight_distinct_world_loot_containers()
    {
        Assert.Equal(8, WorldLootContainers.All.Length);
        Assert.Equal(8, WorldLootContainers.All.Select(container => container.ClassPath).Distinct(StringComparer.Ordinal).Count());
        Assert.All(WorldLootContainers.All, container => Assert.StartsWith(container.Blueprint + ".", container.ClassPath, StringComparison.Ordinal));
    }

    [Fact]
    public void Parent_defaults_match_extracted_salvage_container_blueprints()
    {
        WorldLootContainerDefinition baseDefaults = WorldLootContainers.BaseSalvageContainerDefaults;
        Assert.Null(baseDefaults.ParentBlueprint);
        Assert.Null(baseDefaults.OpenTimeSeconds);
        Assert.Null(baseDefaults.HoldDurationSeconds);
        Assert.Null(baseDefaults.Acquisition);
        Assert.True(baseDefaults.HasPartialReadGaps);
        Assert.Equal("/Game/Pioneer/Audio/Inventory/Container_Stash_Item.Container_Stash_Item", baseDefaults.DepositSoundPath);
        Assert.Equal("/Game/Pioneer/Audio/Interactables/Scavenging/SearchContainer_Loop.SearchContainer_Loop", baseDefaults.SearchingSoundPath);
        Assert.Equal("/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_GenericContainer.DA_PingInfo_GenericContainer", baseDefaults.PingInfoDataAssetPath);
        Assert.Equal(["/Game/Pioneer/Online/Quests/DA_InteractQuest_SearchContainer.DA_InteractQuest_SearchContainer"], baseDefaults.QuestAssetPaths);

        WorldLootContainerDefinition natureDefaults = WorldLootContainers.NatureSalvageContainerDefaults;
        Assert.Equal(baseDefaults.Blueprint, natureDefaults.ParentBlueprint);
        Assert.Equal(3.0, natureDefaults.OpenTimeSeconds);
        Assert.Equal(3.0, natureDefaults.HoldDurationSeconds);
        Assert.Equal(LootAcquisitionMethod.AutoFill, natureDefaults.Acquisition);
        Assert.True(natureDefaults.InstantLoot);
        Assert.Equal(1, natureDefaults.InteractionType);
        Assert.Equal("ID_INTERACTION_HARVEST", natureDefaults.PromptTextKey);
        Assert.Equal("ID_INTERACTION_HARVEST", natureDefaults.SearchPromptTextKey);
        Assert.Equal("/Game/Pioneer/Audio/Interactables/Scavenging/Scavenge_Plant_Complete.Scavenge_Plant_Complete", natureDefaults.OpenedSoundPath);
        Assert.Equal("/Game/Pioneer/Audio/Interactables/Scavenging/Scavenge_Plant_Loop.Scavenge_Plant_Loop", natureDefaults.SearchingSoundPath);
        Assert.Null(natureDefaults.DepositSoundPath);
        Assert.False(natureDefaults.HasPartialReadGaps);
    }

    [Fact]
    public void Fruit_trees_match_dispenser_kick_properties_and_leave_inherited_fields_null()
    {
        foreach (WorldLootContainerDefinition tree in new[] { WorldLootContainers.Apricot, WorldLootContainers.Lemon, WorldLootContainers.Olive })
        {
            Assert.Equal(WorldLootContainers.NatureSalvageContainerDefaults.Blueprint, tree.ParentBlueprint);
            Assert.Null(tree.OpenTimeSeconds);
            Assert.Equal(0.6, tree.HoldDurationSeconds);
            Assert.Equal(LootAcquisitionMethod.Dispenser, tree.Acquisition);
            Assert.Equal(1.0, tree.InteractionAngleMultiplier);
            Assert.Equal("ID_INTERACTION_INTERACT", tree.SearchPromptTextKey);
            Assert.Null(tree.PromptTextKey);
            Assert.Equal(WorldLootContainers.KickAnimationContainerPath, tree.AnimationContainerPath);
            Assert.Equal("/Game/Pioneer/Audio/Character/Movement/Melee/MeleeAttack_Kick_Tree.MeleeAttack_Kick_Tree", tree.OpeningSoundPath);
            Assert.Equal(2, tree.QuestAssetPaths.Length);
            Assert.False(tree.HasPartialReadGaps);
        }

        Assert.Equal(3, WorldLootContainers.Apricot.DispenserLocationsCm.Length);
        Assert.Equal(9, WorldLootContainers.Apricot.TraceVisibilityOptions);
        Assert.Null(WorldLootContainers.Apricot.InteractionRelativeYawDegrees);

        Assert.Equal(3, WorldLootContainers.Lemon.DispenserLocationsCm.Length);
        Assert.Equal(9, WorldLootContainers.Lemon.TraceVisibilityOptions);
        Assert.Equal(94.9999992640952, WorldLootContainers.Lemon.InteractionRelativeYawDegrees);

        Assert.Equal(4, WorldLootContainers.Olive.DispenserLocationsCm.Length);
        Assert.Null(WorldLootContainers.Olive.TraceVisibilityOptions);
        Assert.Null(WorldLootContainers.Olive.InteractionRelativeYawDegrees);
    }

    [Fact]
    public void Shrub_fertilizer_and_volcanic_rock_match_extracted_overrides_and_gaps()
    {
        WorldLootContainerDefinition shrub = WorldLootContainers.Shrub03H;
        Assert.Equal(2.0, shrub.OpenTimeSeconds);
        Assert.Null(shrub.HoldDurationSeconds);
        Assert.Null(shrub.Acquisition);
        Assert.Equal("Loot.Container.TorchGinger", shrub.DynamicLootTypeTag);
        Assert.Null(shrub.SearchingSoundPath);
        Assert.Equal("/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_HarvestableContainer.DA_PingInfo_HarvestableContainer", shrub.PingInfoDataAssetPath);
        Assert.Equal(2, shrub.QuestAssetPaths.Length);
        Assert.True(shrub.HasPartialReadGaps);

        WorldLootContainerDefinition fertilizer = WorldLootContainers.Fertilizer;
        Assert.Equal(2.0, fertilizer.OpenTimeSeconds);
        Assert.Null(fertilizer.HoldDurationSeconds);
        Assert.Null(fertilizer.Acquisition);
        Assert.Null(fertilizer.DynamicLootTypeTag);
        Assert.Equal("/Game/Pioneer/Audio/Interactables/Scavenging/ScavengeComplete_Dirt.ScavengeComplete_Dirt", fertilizer.OpenedSoundPath);
        Assert.Null(fertilizer.SearchingSoundPath);
        Assert.Equal("/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_HarvestableContainer.DA_PingInfo_HarvestableContainer", fertilizer.PingInfoDataAssetPath);
        Assert.True(fertilizer.HasPartialReadGaps);

        WorldLootContainerDefinition rock = WorldLootContainers.VolcanicRockTemp;
        Assert.Null(rock.OpenTimeSeconds);
        Assert.Null(rock.HoldDurationSeconds);
        Assert.Equal("ID_INTERACTION_BREAK", rock.PromptTextKey);
        Assert.Equal("ID_INTERACTION_BREAK", rock.SearchPromptTextKey);
        Assert.Equal(WorldLootContainers.PryFromAboveAnimationContainerPath, rock.AnimationContainerPath);
        Assert.Equal(new Vector3D(31.598495301367194, -8.59084394733145e-08, 54.0750109857091), rock.InteractionRelativeLocationCm);
        Assert.False(rock.HasPartialReadGaps);
    }

    [Fact]
    public void Android_lids_match_extracted_stack_weights_alignment_sounds_and_gaps()
    {
        LootStackTargetWeight[] expectedStacks =
        [
            new LootStackTargetWeight(2, 2),
            new LootStackTargetWeight(3, 1),
        ];

        foreach (WorldLootContainerDefinition lid in new[] { WorldLootContainers.Android01LidA, WorldLootContainers.Android01LidB })
        {
            Assert.Equal(WorldLootContainers.BaseSalvageContainerDefaults.Blueprint, lid.ParentBlueprint);
            Assert.Equal(2.0, lid.OpenTimeSeconds);
            Assert.Null(lid.HoldDurationSeconds);
            Assert.Equal(1.0, lid.AlignmentTimeSeconds);
            Assert.Equal(1.0, lid.InteractionAngleMultiplier);
            Assert.Equal(expectedStacks, lid.StaticLootSpawnTargetStacks);
            Assert.Equal("/Game/Pioneer/Audio/Interactables/Scavenging/Scavenge_ComputerSmall_Complete.Scavenge_ComputerSmall_Complete", lid.OpenedSoundPath);
            Assert.Equal("/Game/Pioneer/Audio/Interactables/Scavenging/SearchContainer_DroneSmall.SearchContainer_DroneSmall", lid.SearchingSoundPath);
            Assert.Null(lid.AnimationContainerPath);
            Assert.True(lid.HasPartialReadGaps);
        }

        Assert.Equal(new Vector3D(0.0, 30.0, 0.0), WorldLootContainers.Android01LidA.SoundOffsetCm);
        Assert.Null(WorldLootContainers.Android01LidA.InteractionRelativeYawDegrees);

        Assert.Equal(new Vector3D(0.0, 20.0, 0.0), WorldLootContainers.Android01LidB.SoundOffsetCm);
        Assert.Equal(-179.99999860565373, WorldLootContainers.Android01LidB.InteractionRelativeYawDegrees);
    }
}
