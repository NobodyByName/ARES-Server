using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Tests.Game;

public sealed class DownedFlareTests
{
    private const ulong Pawn = 2000;

    private static ReplicationCatalog Catalog => GameReplication.Catalog;

    private static PropertyCodec Codec() => new(new ValueCodec(Catalog, [KnownEnums.NetRole], new Dictionary<ulong, string> { [Pawn] = PlayerClasses.Pawn.Class }));

    [Fact]
    public void Launcher_and_flare_checksums_are_the_blueprint_export_checksums()
    {
        Assert.Equal(1205424813U, Catalog.Class(DownedFlares.LauncherActorClass).Checksum);
        Assert.Equal(1790417941U, Catalog.Class(DownedFlares.FlareActorClass).Checksum);
        Assert.Equal(1205424813U, Catalog.ReferenceClasses[DownedFlares.Launcher.Class].ExportChecksum);
        Assert.Equal(1790417941U, Catalog.ReferenceClasses[DownedFlares.Flare.Class].ExportChecksum);
        Assert.True(Catalog.IsA(DownedFlares.Launcher.Class, ClassPaths.Actor));
        Assert.True(Catalog.IsA(DownedFlares.Flare.Class, ClassPaths.EmbarkActor));
    }

    [Fact]
    public void Archetypes_are_the_class_defaults_of_the_downed_actor_classes()
    {
        Assert.EndsWith("." + GameNames.DownedActors.FlareLauncher, DownedFlares.Launcher.Class, StringComparison.Ordinal);
        Assert.EndsWith("." + GameNames.DownedActors.Flare, DownedFlares.Flare.Class, StringComparison.Ordinal);
        Assert.Equal("/Game/Pioneer/Core/Gameplay/BP_DBNO_FlareLauncher.Default__BP_DBNO_FlareLauncher_C", DownedFlares.Launcher.Archetype);
        Assert.Equal("/Game/Pioneer/Core/Gameplay/BP_DBNO_FlareActor.Default__BP_DBNO_FlareActor_C", DownedFlares.Flare.Archetype);
    }

    [Fact]
    public void Members_use_the_wire_handles()
    {
        PropertyLayout launcher = new(Catalog, DownedFlares.LauncherActorClass);
        const string Attachment = PropertyNames.AttachmentReplication;
        (string Path, int Handle)[] launcherHandles =
        [
            (PropertyNames.RemoteRole, 5),
            ($"{Attachment}.{PropertyNames.AttachParent}", 6),
            ($"{Attachment}.{PropertyNames.LocationOffset}", 7),
            ($"{Attachment}.{PropertyNames.RelativeScale3D}", 8),
            ($"{Attachment}.{PropertyNames.AttachComponent}", 11),
            (PropertyNames.Role, 14),
            (PropertyNames.TotalTime, 16),
        ];
        Assert.All(launcherHandles, expected => Assert.Equal(expected.Handle, launcher.Command(expected.Path).Handle));

        PropertyLayout flare = new(Catalog, DownedFlares.FlareActorClass);
        (string Path, int Handle)[] flareHandles =
        [
            (PropertyNames.RemoteRole, 5),
            (PropertyNames.ReplicatedMovement, 12),
            (PropertyNames.Role, 14),
            (PropertyNames.TotalTime, 17),
            (PropertyNames.FizzleOutValue, 18),
        ];
        Assert.All(flareHandles, expected => Assert.Equal(expected.Handle, flare.Command(expected.Path).Handle));
    }

    [Fact]
    public void Launcher_and_flare_properties_round_trip_through_the_property_codec()
    {
        PropertyCodec codec = Codec();
        DownedFlareProperties launcher = new()
        {
            Role = NetRole.Authority,
            RemoteRole = NetRole.SimulatedProxy,
            AttachParent = Pawn,
            LocationOffset = DownedFlares.LauncherOffset,
            RelativeScale = DownedFlares.LauncherScale,
            TotalTime = DownedFlares.TotalTime,
        };
        PropertyLayout launcherLayout = new(Catalog, DownedFlares.LauncherActorClass);
        Dictionary<string, object?> decoded = codec.Decode(launcherLayout, codec.Encode(launcherLayout, launcher.ToValues()), swapActorRoles: false);
        Assert.Equal([5, 6, 7, 8, 14, 16], decoded.Keys.Select(path => launcherLayout.Command(path).Handle).Order());
        Assert.Equal(launcher, DownedFlareProperties.FromValues(decoded));

        DownedFlareProperties flare = new()
        {
            Role = NetRole.Authority,
            RemoteRole = NetRole.SimulatedProxy,
            Movement = new RepMovement(new Vector3D(434238, 585427, -37009), default) { LinearVelocity = new Vector3D(0, 0, 2131), RepPhysics = true },
            TotalTime = DownedFlares.TotalTime,
            FizzleOutValue = 1500,
        };
        PropertyLayout flareLayout = new(Catalog, DownedFlares.FlareActorClass);
        decoded = codec.Decode(flareLayout, codec.Encode(flareLayout, flare.ToValues()), swapActorRoles: false);
        Assert.Equal([5, 12, 14, 17, 18], decoded.Keys.Select(path => flareLayout.Command(path).Handle).Order());
        Assert.Equal(flare, DownedFlareProperties.FromValues(decoded));
        Assert.Throws<InvalidPacketException>(() => DownedFlareProperties.FromValues(new Dictionary<string, object?> { [PropertyNames.TotalTime] = 1 }));
    }
}
