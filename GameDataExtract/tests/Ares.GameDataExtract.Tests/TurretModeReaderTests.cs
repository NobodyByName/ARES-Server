using Ares.GameDataExtract.Enemies;
using Ares.GameDataExtract.Enemies.Abilities;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;

namespace Ares.GameDataExtract.Tests;

/// <summary>A capability that chooses between turret state machines by its target's distance.</summary>
public sealed class TurretModeReaderTests
{
    private static readonly PropertyBag s_close = Bag([]);
    private static readonly PropertyBag s_mid = Bag([]);
    private static readonly PropertyBag s_far = Bag([]);

    [Fact]
    public void The_machines_a_starting_conduit_leads_to_are_its_choices()
    {
        PropertyBag start = Node(1, starts: true);
        PropertyBag[] nodes = [Way(1, 2, "ToClose"), Machine(3, "Far", false), start, Machine(2, "Close", false), Way(1, 3, "ToFar"), Way(2, 3, "Between"), Node(4, starts: false)];

        Assert.Equal([("Close", "ToClose"), ("Far", "ToFar")], TurretModeReader.Choices(nodes));
    }

    [Fact]
    public void A_graph_that_starts_in_a_machine_or_nowhere_has_no_choices()
    {
        Assert.Empty(TurretModeReader.Choices([Machine(1, "Turret", true), Machine(2, "Other", false), Way(1, 2, "Way")]));
        Assert.Empty(TurretModeReader.Choices([Node(1, starts: false), Machine(2, "Other", false), Way(1, 2, "Way")]));
    }

    [Fact]
    public void Machines_are_ordered_from_the_nearest_target_on()
    {
        IReadOnlyList<TurretMode> modes = TurretModeReader.ByDistance([(s_far, -1, 2000), (s_close, 1200, -1), (s_mid, 2000, 1200)], "Gun");

        Assert.Equal([1200, 2000, null], modes.Select(mode => mode.Within));
        Assert.Equal([s_close, s_mid, s_far], modes.Select(mode => mode.Values));
    }

    [Theory]
    [InlineData(1200, 1500, -1)]
    [InlineData(1200, 1000, -1)]
    [InlineData(1200, 1200, 2000)]
    [InlineData(-1, 1200, -1)]
    [InlineData(1200, -1, -1)]
    public void Distances_that_overlap_or_leave_some_out_are_not_supported(double nearer, double farther, double lastNearer)
    {
        Assert.Throws<UnsupportedCapabilityException>(() => TurretModeReader.ByDistance([(s_close, nearer, -1), (s_far, lastNearer, farther)], "Gun"));
    }

    [Fact]
    public void Two_machines_can_be_told_apart_by_the_number_of_targets()
    {
        TurretCrowd modes = TurretModeReader.ByTargets([(default, Targets(least: 4)), (default, Targets(most: 3))], "Rain");

        Assert.Equal(4, modes.Targets);
    }

    [Theory]
    [InlineData(4, 4)]
    [InlineData(5, 3)]
    [InlineData(null, 3)]
    public void Numbers_of_targets_that_overlap_or_leave_some_out_are_not_supported(int? least, int most)
    {
        Assert.Throws<UnsupportedCapabilityException>(() => TurretModeReader.ByTargets([(default, Targets(least: least)), (default, Targets(most: most))], "Rain"));
    }

    private static PropertyBag Targets(int? least = null, int? most = null)
    {
        Dictionary<string, object> values = [];
        if (least is { } from)
        {
            values["MinTargets"] = from;
        }

        if (most is { } to)
        {
            values["MaxTargets"] = to;
        }

        return Bag(values);
    }

    private static PropertyBag Node(uint id, bool starts) => Bag(new Dictionary<string, object> { [StateMachineStructs.Guid] = Guid(id), [StateMachineStructs.IsRootNode] = starts });

    private static PropertyBag Machine(uint id, string template, bool starts) => Bag(new Dictionary<string, object>
    {
        [StateMachineStructs.Guid] = Guid(id),
        [StateMachineStructs.IsRootNode] = starts,
        [StateMachineStructs.ReferencedTemplateName] = template,
    });

    private static PropertyBag Way(uint from, uint to, string template) => Bag(new Dictionary<string, object>
    {
        [StateMachineStructs.FromGuid] = Guid(from),
        [StateMachineStructs.ToGuid] = Guid(to),
        [StateMachineStructs.TemplateName] = template,
    });

    private static uint[] Guid(uint id) => [id, 0, 0, 0];

    private static PropertyBag Bag(Dictionary<string, object> values) => new(new StructSchema("Node", []), values);
}
