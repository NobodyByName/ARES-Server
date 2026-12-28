using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="ItemsLaunchersBatchOneCatalog"/>.
/// </summary>
public sealed class ItemsLaunchersBatchOneCatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedPackageBreakdown()
    {
        ImmutableArray<ItemLauncherPersistenceDefinition> persistence = ItemsLaunchersBatchOneCatalog.PersistenceAssets;
        ImmutableArray<ItemLauncherUiMetaDataPackageDefinition> uiPackages = ItemsLaunchersBatchOneCatalog.UiMetaDataPackages;
        ImmutableArray<ItemLauncherUpgradeDefinition> upgrades = ItemsLaunchersBatchOneCatalog.UpgradeAssets;

        Assert.Equal(12, persistence.Length);
        Assert.Equal(5, uiPackages.Length);
        Assert.Equal(9, uiPackages.Sum(p => p.Items.Length));
        Assert.Equal(3, upgrades.Length);
        Assert.Equal(12, persistence.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(12, persistence.Select(p => p.AssetId).Distinct().Count());
        Assert.All(uiPackages, p => Assert.Null(p.OuterPayload));
        Assert.All(uiPackages.SelectMany(p => p.Items), i => Assert.Null(i.PersistenceDataAsset));
        Assert.Null(ItemsLaunchersBatchOneCatalog.SkinSlot.PersistenceDataAsset);
        Assert.Null(ItemsLaunchersBatchOneCatalog.UndecodedAnimationContainerPayload);
    }

    [Fact]
    public void RepresentativeAssets_PreserveVerbatimTagsIdsAndTypos()
    {
        ItemLauncherPersistenceDefinition antiArc = ItemsLaunchersBatchOneCatalog.PersistenceAssets
            .Single(p => p.AssetName == "DA_Persistence_Launcher_AntiArc_Medium_01");
        ItemLauncherUpgradeDefinition incendiary = ItemsLaunchersBatchOneCatalog.UpgradeAssets
            .Single(u => u.AssetName == "DA_Upgrade_Launcher_AntiArc_Medium_01_IncendiaryRounds");
        ItemLauncherUiMetaDataPackageDefinition baseUi = ItemsLaunchersBatchOneCatalog.UiMetaDataPackages
            .Single(p => p.AssetName == "DA_UIMetaData_Launcher_AntiArc_Medium_01");

        Assert.Equal("Online.Item.Weapon.Launcher.AntiARC_01", antiArc.IdentifierTag);
        Assert.Equal(-1247702575, antiArc.AssetId);
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_INCENDIARYGRENADES", incendiary.DisplayNameKey);
        Assert.Equal(5, baseUi.Items.Length);
        Assert.Contains("Online.Release.2.0", ItemsLaunchersBatchOneCatalog.SkinSlot.Tags);
        Assert.Equal(3, ItemsLaunchersBatchOneCatalog.RecoilProfile.SampleCount);
    }
}
