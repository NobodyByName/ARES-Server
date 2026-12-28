using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="EnvironmentPropsBatch2Catalog"/>.
/// </summary>
public sealed class EnvironmentPropsBatch2CatalogTests
{
    [Fact]
    public void AllLootContainers_ContainsNineteenEntriesIncludingAntenaaAndMaterialOverrides()
    {
        ImmutableArray<EnvironmentPropsBatch2LootContainerDefinition> entries = EnvironmentPropsBatch2Catalog.AllLootContainers;

        Assert.Equal(19, entries.Length);
        Assert.Equal(19, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(19, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Contains(entries, e => e.Name == "DA_LootContainer_Antenaa_XL_01_Lid_01_A");
        Assert.Contains(entries, e => e.Name == "DA_LootContainer_Antenaa_XL_01_Lid_02_A");

        foreach (EnvironmentPropsBatch2LootContainerDefinition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/Environment/Props/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.ContainerClasses);
            Assert.Equal(2, entry.DevelopmentAvailability);
            foreach (EnvironmentPropsBatch2MaterialOverride mat in entry.MaterialOverrideContainerClasses)
            {
                Assert.Null(mat.ContainerClasses);
            }
        }

        Assert.Equal(4, entries.Count(e => e.IgnoreMaterialOverrides == true));
        Assert.Equal(6, entries.Count(e => e.MaxContainersPerGroup == 1));
        Assert.Equal(2, entries.Single(e => e.Name == "DA_LootContainer_Gvt_BinTrash_01_A").MaterialOverrideContainerClasses.Length);
        Assert.Equal(2, entries.Single(e => e.Name == "DA_LootContainer_Gvt_Computer_03").MaterialOverrideContainerClasses.Length);
        Assert.Equal(7, entries.Single(e => e.Name == "DA_LootContainer_Gvt_Desk_01").MaterialOverrideContainerClasses.Length);
    }

    [Fact]
    public void AllWorkshopPersistence_ContainsFiveExactAssetIds()
    {
        ImmutableArray<EnvironmentPropsBatch2PersistenceDefinition> entries = EnvironmentPropsBatch2Catalog.AllWorkshopPersistence;

        Assert.Equal(5, entries.Length);
        Assert.Equal(-214902808, entries.Single(e => e.Name == "DA_Persistence_Workshop").AssetId);
        Assert.Equal(-725542566, entries.Single(e => e.Name == "DA_Persistence_Workshop_Room_A_01").AssetId);
        Assert.Equal(-159098122, entries.Single(e => e.Name == "DA_Persistence_Workshop_Room_B_01").AssetId);
        Assert.Equal(-1462300809, entries.Single(e => e.Name == "DA_Persistence_Workshop_Room_C_01").AssetId);
        Assert.Equal(13529440, entries.Single(e => e.Name == "DA_Persistence_Workshop_Room_D_01").AssetId);
    }

    [Fact]
    public void VoidSpaceBackgroundSettings_PreservesDecodedValuesAndNullUndecodedFields()
    {
        EnvironmentPropsBatch2VoidSpaceSettingsDefinition settings = EnvironmentPropsBatch2Catalog.VoidSpaceBackgroundSettings;

        Assert.Equal("DA_VoidSpaceBackgroundSettings", settings.Name);
        Assert.Null(settings.DefaultBackdropClass);
        Assert.Equal(4, settings.DefaultLightColor.Length);
        Assert.Equal(0.840997d, settings.DefaultLightColor[0]);
        Assert.Equal(3, settings.BackdropSettingsCount);
        Assert.Null(settings.BackdropSettingsData);
        Assert.Equal(4, settings.SceneFogSettings.Length);
        Assert.True(settings.SceneFogSettings.Single(s => s.SceneTag == "FE.Background.Character.Void.Ground").ApplyOffset);
        Assert.Equal(4, settings.ScreensWithGroundFog.Length);
        Assert.Contains("UI.Nav.BattlePassV2.Details", settings.ScreensWithGroundFog);
    }
}
