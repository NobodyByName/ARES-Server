using Ares.Structs.Game.Collision;

namespace Ares.Structs.Tests.Game;

public sealed class ComponentCollisionDefaultsTests
{
    [Theory]
    [InlineData("HarvesterCore:DamageVolume", "OverlapOnlyPlayerPawn")]
    [InlineData("DistantArcActivityManager:SmokePlumeMesh", "NoCollision")]
    [InlineData("FlashFreeze:LocalVolumetricFog", "NoCollision")]
    [InlineData("HarvesterCore:AnyOtherMesh", "BlockAllDynamic")]
    public void A_scripts_mesh_blocks_everything_unless_the_script_turns_its_collision_off(string component, string profile) =>
        Assert.Equal(new ComponentCollisionDefault(profile, false),
            ComponentCollisionDefaults.Find("/Script/Angelscript.Default__" + component, StaticMeshComponentMembers.ClassPath));
}
