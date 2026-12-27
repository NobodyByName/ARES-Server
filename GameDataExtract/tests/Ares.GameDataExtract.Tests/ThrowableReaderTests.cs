using System.Text.Json;
using Ares.Common.GameData;
using Ares.GameDataExtract.Items;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Tests;

/// <summary>Synthetic unit tests for <see cref="ThrowableReader"/> defaults, <see cref="EngineStructs.GameplayCueTag"/>, and <see cref="ThrowableDefinition"/> serialization.</summary>
public sealed class ThrowableReaderTests
{
    [Fact]
    public void Class_defaults_match_u_throwable_item()
    {
        Assert.Equal(1, ThrowableReader.DefaultThrowingDuration);
        Assert.Equal(800, ThrowableReader.DefaultMaxLaunchVelocity);
        Assert.Equal(0.05, ThrowableReader.DefaultLowestLaunchVelocityFactor);
        Assert.True(ThrowableReader.DefaultSpawnOnThrow);
    }

    [Fact]
    public void Gameplay_cue_tag_is_registered_in_engine_structs()
    {
        Assert.True(EngineStructs.ByPath.TryGetValue("/Script/GameplayAbilities.GameplayCueTag", out StructSchema? schema));
        Assert.Same(EngineStructs.GameplayCueTag, schema);
        PropertyField? field = Assert.Single(schema.Members);
        Assert.NotNull(field);
        Assert.Equal("GameplayCueTag", field.Name);
        Assert.Equal(PropertyType.StructOf(EngineStructs.GameplayTag), field.Type);
    }

    [Fact]
    public void Throwable_definition_round_trips_through_game_data_json()
    {
        ThrowableDefinition original = new(
            "DA_Item_HEGrenade",
            "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/BP_Item_HEGrenade.BP_Item_HEGrenade_C",
            787027311,
            "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/BP_WItem_HEGrenade.BP_WItem_HEGrenade_C",
            RemoteTrigger: false,
            ThrowingDuration: ThrowableReader.DefaultThrowingDuration,
            MaxLaunchVelocity: 2160,
            LowestLaunchVelocityFactor: ThrowableReader.DefaultLowestLaunchVelocityFactor,
            SpawnOnThrow: ThrowableReader.DefaultSpawnOnThrow,
            TriggerType: "Start",
            FuseSeconds: 3,
            Blast: new JumpMineBlast(
                new BlastArea("GETT_HEGrenade_C", 750, [], true),
                true,
                [],
                new ArcAttackDamage(ArcDamageType.Explosive, 80)));

        string json = JsonSerializer.Serialize(original, GameDataJsonContext.Default.ThrowableDefinition);
        Assert.Contains("\"triggerType\":\"Start\"", json, StringComparison.Ordinal);

        ThrowableDefinition? roundTripped = JsonSerializer.Deserialize(json, GameDataJsonContext.Default.ThrowableDefinition);
        Assert.NotNull(roundTripped);
        Assert.Equal(original.TechnicalName, roundTripped.TechnicalName);
        Assert.Equal(original.TriggerType, roundTripped.TriggerType);
        Assert.Equal(original.FuseSeconds, roundTripped.FuseSeconds);
        Assert.Equal(original.ThrowingDuration, roundTripped.ThrowingDuration);
        Assert.Equal(original.MaxLaunchVelocity, roundTripped.MaxLaunchVelocity);
        Assert.Equal(original.LowestLaunchVelocityFactor, roundTripped.LowestLaunchVelocityFactor);
        Assert.Equal(original.SpawnOnThrow, roundTripped.SpawnOnThrow);
    }
}
