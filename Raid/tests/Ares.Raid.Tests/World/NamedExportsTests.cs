using Ares.Raid.World.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.Tests.World;

/// <summary>Tests for <see cref="NamedExports"/>.</summary>
public sealed class NamedExportsTests
{
    private const ulong First = 0x1001;

    /// <summary>An object is named inside its package, and both take the next ids.</summary>
    [Fact]
    public void An_object_is_named_after_its_package()
    {
        NamedExports exports = new(First);
        Assert.Equal(First + 2, exports.Add("/Game/Things/BP_Box.Default__BP_Box_C"));
        Assert.Equal(First + 6, exports.Add("/Game/Things/SM_Box.SM_Box"));

        IReadOnlyDictionary<ulong, ObjectExport> records = exports.Build().Records;
        Assert.Equal(4, records.Count);
        Assert.Equal(new StaticObjectExport(First, 0, "/Game/Things/BP_Box", 0, false), records[First]);
        Assert.Equal(new StaticObjectExport(First + 2, First, "Default__BP_Box_C", 0, false), records[First + 2]);
        Assert.Equal(new StaticObjectExport(First + 6, First + 4, "SM_Box", 0, false), records[First + 6]);
    }

    /// <summary>An object added again keeps its id.</summary>
    [Fact]
    public void An_object_is_named_once()
    {
        NamedExports exports = new(First);
        ulong box = exports.Add("/Game/Things/SM_Box.SM_Box");
        Assert.Equal(box, exports.Add("/Game/Things/SM_Box.SM_Box"));
        Assert.Equal(box, exports.AddAsset("/Game/Things/SM_Box"));
        Assert.Equal(2, exports.Build().Records.Count);
    }

    /// <summary>A class default is named from the path of its class.</summary>
    [Fact]
    public void A_class_default_is_named_from_its_class()
    {
        NamedExports exports = new(First);
        ulong archetype = exports.AddClassDefault("/Game/Things/BP_Box.BP_Box_C");
        Assert.Equal(new StaticObjectExport(archetype, First, "Default__BP_Box_C", 0, false), exports.Build().Records[archetype]);
    }
}
