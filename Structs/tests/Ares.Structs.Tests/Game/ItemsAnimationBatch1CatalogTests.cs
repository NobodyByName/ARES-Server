using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked <c>DA_Animation_Container_*</c> assets from <c>next-batch-items-animation-1.json</c> and explicit nulls.</summary>
public sealed class ItemsAnimationBatch1CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_unique_containers()
    {
        Assert.Equal(25, ItemsAnimationBatch1Catalog.Containers.Length);
        Assert.Equal(25, ItemsAnimationBatch1Catalog.Containers.Select(c => c.Name).Distinct().Count());
        Assert.All(ItemsAnimationBatch1Catalog.Containers, c =>
        {
            Assert.Equal(1, c.CombatLocomotionStyle);
            Assert.Null(c.BasePosePath);
            Assert.Null(c.PrimaryUseAnimationsPath);
            Assert.Null(c.SecondaryUseAnimationsPath);
        });
    }

    [Fact]
    public void Key_tags_sizes_and_absent_fields_match_extracted_json()
    {
        ItemsAnimationBatch1ContainerDefinition arcPowercell = ItemsAnimationBatch1Catalog.Containers
            .Single(c => c.Name == "DA_Animation_Container_ARCPowercell_01");
        Assert.Equal("Animation.Item.Gadget.Handheld", arcPowercell.AnimationTag);
        Assert.Null(arcPowercell.RightHandItemSize);
        Assert.Null(arcPowercell.LeftHandItemShape);
        Assert.Null(arcPowercell.LeftHandItemSize);

        ItemsAnimationBatch1ContainerDefinition thermalStone = ItemsAnimationBatch1Catalog.Containers
            .Single(c => c.Name == "DA_Animation_Container_Carry_ThermalStone");
        Assert.Equal("Animation.Item.Gadget.TwoHanded", thermalStone.AnimationTag);
        Assert.Null(thermalStone.PrimaryUseAnimationsImport);
        Assert.Null(thermalStone.SecondaryUseAnimationsImport);
        Assert.Equal(10.231994, thermalStone.RightHandItemSize);
        Assert.Equal(13.176013, thermalStone.LeftHandItemSize);

        ItemsAnimationBatch1ContainerDefinition multiPower = ItemsAnimationBatch1Catalog.Containers
            .Single(c => c.Name == "DA_Animation_Container_Carryable_MultiPowerStation");
        Assert.Equal(2, multiPower.RightHandItemSize);
        Assert.Equal(15.904001, multiPower.LeftHandItemSize);
        Assert.Equal(3, multiPower.LeftHandItemShape);

        ItemsAnimationBatch1ContainerDefinition expiredPasta = ItemsAnimationBatch1Catalog.Containers
            .Single(c => c.Name == "DA_Animation_Container_ExpiredPasta_01");
        Assert.Equal(2.7, expiredPasta.RightHandItemSize);
        Assert.Equal(8, expiredPasta.LeftHandItemSize);
        Assert.Null(expiredPasta.LeftHandItemShape);

        Assert.Equal(8, ItemsAnimationBatch1Catalog.Containers.Count(c => c.PrimaryUseAnimationsImport is null));
        Assert.Equal(17, ItemsAnimationBatch1Catalog.Containers.Count(c => c.SecondaryUseAnimationsImport is null));
        Assert.Equal(5, ItemsAnimationBatch1Catalog.Containers.Count(c => c.RightHandItemSize is null));
        Assert.Equal(8, ItemsAnimationBatch1Catalog.Containers.Count(c => c.LeftHandItemSize is null));
    }
}
