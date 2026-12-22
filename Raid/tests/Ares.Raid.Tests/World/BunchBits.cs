using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

// Whether a bunch sent on a channel carries a content block first or last among the blocks it groups.
internal static class BunchBits
{
    public static bool StartsWith(ChannelBunch bunch, ChannelBunch block) =>
        !bunch.PackageExports && bunch.Channel == block.Channel && bunch.PayloadBits >= block.PayloadBits && Equal(bunch, 0, block);

    public static bool EndsWith(ChannelBunch bunch, ChannelBunch block) =>
        !bunch.PackageExports && bunch.Channel == block.Channel && bunch.PayloadBits >= block.PayloadBits && Equal(bunch, bunch.PayloadBits - block.PayloadBits, block);

    private static bool Equal(ChannelBunch bunch, long from, ChannelBunch block)
    {
        BitReader sent = new(bunch.Payload, bunch.PayloadBits);
        for (long skipped = 0; skipped < from; skipped++)
        {
            sent.ReadBit();
        }

        BitReader expected = new(block.Payload, block.PayloadBits);
        for (long bit = 0; bit < block.PayloadBits; bit++)
        {
            if (sent.ReadBit() != expected.ReadBit())
            {
                return false;
            }
        }

        return true;
    }
}
