using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Tests.Game;

/// <summary>The nodes of the kinds of firearm against the descriptors of the character state.</summary>
public sealed class FirearmNodesTests
{
    [Fact]
    public void Every_kind_of_node_has_the_plain_fields_in_order_around_its_own()
    {
        IReadOnlyList<PendulumField> plain = PendulumRegistry.Descriptors[FirearmNodes.Plain.Descriptor].Fields;
        foreach (FirearmNodeLayout layout in FirearmNodes.ByScriptClass.Values)
        {
            IReadOnlyList<PendulumField> fields = PendulumRegistry.Descriptors[layout.Descriptor].Fields;
            int[] mapped = [.. Enumerable.Range(0, plain.Count).Select(layout.Field)];

            Assert.Equal(Enumerable.Range(0, fields.Count), mapped.Concat(layout.OwnFields).Order());
            Assert.Equal(plain.Select(Shape), mapped.Select(field => Shape(fields[field])));
        }
    }

    /// <summary>A wrong count moves every node behind the gun's, so a change of one has to be meant.</summary>
    [Fact]
    public void Each_kind_of_node_takes_its_own_number_of_pages()
    {
        Assert.Equal(1, FirearmNodes.Plain.Pages);
        Assert.Equal(1, FirearmNodes.ChargedBurst.Pages);
        Assert.Equal(2, FirearmNodes.Railgun.Pages);
        Assert.Equal(2, FirearmNodes.Beam.Pages);
        Assert.Equal(4, FirearmNodes.EnergyShotgun.Pages);
    }

    // What a value of the field may be, wherever the node keeps it.
    private static string Shape(PendulumField field) => field switch
    {
        PendulumScalarField scalar => $"{scalar.Width} bytes below {scalar.Maximum}, {scalar.Default} by {scalar.Delta}, {scalar.Flags}",
        PendulumArrayField array => $"array of {array.Capacity}, {array.Flags}",
        _ => $"{field.GetType().Name} {field.Flags}",
    };
}
