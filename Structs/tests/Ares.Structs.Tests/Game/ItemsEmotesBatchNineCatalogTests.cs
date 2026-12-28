using Ares.Structs.Game.Emotes;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 packages / 33 exports from <c>next-batch-items-emotes-9.json</c>.</summary>
public sealed class ItemsEmotesBatchNineCatalogTests
{
    [Fact]
    public void Catalog_counts_match_extracted_schema_breakdown_and_explicit_nulls()
    {
        Assert.Equal(10, ItemsEmotesBatchNineCatalog.PersistenceAssets.Length);
        Assert.Equal(8, ItemsEmotesBatchNineCatalog.UiMetaDataItems.Length);
        Assert.Equal(8, ItemsEmotesBatchNineCatalog.UiMetaDataOuters.Length);
        Assert.Equal(7, ItemsEmotesBatchNineCatalog.Emotes.Length);

        Assert.All(ItemsEmotesBatchNineCatalog.PersistenceAssets, p =>
        {
            Assert.True(p.ReadComplete);
            Assert.Equal("ScriptImport:3a2e3362c240f94b", p.ClassImport);
            Assert.NotNull(p.IdentifierTagName);
            Assert.NotNull(p.AssetId);
        });

        Assert.All(ItemsEmotesBatchNineCatalog.UiMetaDataItems, ui =>
        {
            Assert.True(ui.ReadComplete);
            Assert.Equal("ScriptImport:19ffb1aae356f055", ui.ClassImport);
            Assert.Null(ui.ResolvedPersistencePath);
            Assert.NotNull(ui.Text);
            Assert.Null(ui.Text.Source);
        });

        Assert.All(ItemsEmotesBatchNineCatalog.UiMetaDataOuters, outer =>
        {
            Assert.Equal("ScriptImport:2b79c39079edd6b7", outer.ClassImport);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", outer.SchemaStatus);
            Assert.Null(outer.DecodedProperties);
        });

        Assert.All(ItemsEmotesBatchNineCatalog.Emotes, em =>
        {
            Assert.True(em.ReadComplete);
            Assert.Equal("ScriptImport:65ec353dd6265fc", em.ClassImport);
            Assert.Null(em.ResolvedPersistencePath);
            Assert.NotNull(em.AnimationData);
            Assert.Null(em.AnimationData.ResolvedAnimSequencePath);
        });
    }

    [Fact]
    public void Emote_optional_field_presence_matches_extracted_json()
    {
        Assert.Equal(4, ItemsEmotesBatchNineCatalog.Emotes.Count(e => e.AllowInCrouch is not null));
        Assert.Equal(4, ItemsEmotesBatchNineCatalog.Emotes.Count(e => e.BlockShooting is not null));
        Assert.Equal(3, ItemsEmotesBatchNineCatalog.Emotes.Count(e => e.DialogueTagName is not null));
        Assert.Equal(3, ItemsEmotesBatchNineCatalog.Emotes.Count(e => e.HighestAllowedLocoMode is not null));
        Assert.Equal(1, ItemsEmotesBatchNineCatalog.Emotes.Count(e => e.DialogueDelay is not null));
        Assert.Equal(1, ItemsEmotesBatchNineCatalog.Emotes.Count(e => e.EmoteTypeTagName is not null));
    }

    [Fact]
    public void Sorry_emote_preserves_exact_fields()
    {
        EmoteDataBatchNineDefinition sorry = Assert.Single(
            ItemsEmotesBatchNineCatalog.Emotes,
            e => e.ExportName == "DA_Emote_Sorry");
        Assert.Equal(83, sorry.SerialSize);
        Assert.Equal(3, sorry.HighestAllowedLocoMode);
        Assert.False(sorry.BlockShooting);
        Assert.Equal("DialogueBucket.Any.EmoteSorry", sorry.DialogueTagName);
        Assert.NotNull(sorry.AnimationData);
        Assert.Equal(-1, sorry.AnimationData.AnimSequenceImportIndex);
        Assert.Null(sorry.AnimationData.ResolvedAnimSequencePath);
        Assert.Equal("Animation.Emote.Upperbody.Thank", sorry.AnimationData.AnimTagName);
        Assert.Equal(-9, sorry.PersistenceImportIndex);
        Assert.Equal(2, sorry.DevelopmentAvailability);
    }
}
