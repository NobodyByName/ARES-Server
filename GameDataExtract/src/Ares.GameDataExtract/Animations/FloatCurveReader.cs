using System.Buffers.Binary;
using System.Text;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Core.Assets;

namespace Ares.GameDataExtract.Animations;

/// <summary>
/// A float curve of an animation sequence: the keys of the rich-curve codec (<see cref="AnimationFormats.CurveCodecName"/>),
/// linear between keys and constant outside them.
/// </summary>
internal sealed class FloatCurveReader
{
    private readonly float[] _times;
    private readonly float[] _values;

    private FloatCurveReader(float[] times, float[] values) => (_times, _values) = (times, values);

    /// <summary>
    /// Reads one curve. The sequence stores the curve names as a counted list and, after the curve codec's object path, a
    /// sized stream that starts with one <see cref="AnimationFormats.CurveDescriptionSize"/>-byte description per curve.
    /// </summary>
    /// <param name="package">The animation's package.</param>
    /// <param name="sequence">The animation sequence export.</param>
    /// <param name="name">The curve's name, in any case.</param>
    /// <returns>The curve, or null when the sequence has no curve of that name.</returns>
    /// <exception cref="InvalidDataException">The curves do not have the expected layout or a key format is not supported.</exception>
    public static FloatCurveReader? Read(CookedPackage package, ZenExport sequence, string name)
    {
        if (!package.Header.Names.Any(entry => entry.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            return null;
        }

        int start = CookedPackage.StartOf(sequence);
        ReadOnlySpan<byte> export = package.Data.AsSpan(start, (int)sequence.SerialSize);
        byte[] codec = [.. Encoding.ASCII.GetBytes(AnimationFormats.CurveCodecName), 0];
        int at = ExportBytes.Find(export, codec);
        if (at < 0 || ExportBytes.Find(export, codec, at + 1) >= 0)
        {
            throw new InvalidDataException($"{package.Name}: the curve codec is not found once");
        }

        at += codec.Length;
        ReadOnlySpan<byte> stream = export.Slice(at + sizeof(int), ExportBytes.Int32(export, at));
        int count = Curves(stream);
        int index = IndexOf(package, start, at, count, name)
            ?? throw new InvalidDataException($"{package.Name}: the list of {count} curve names is not found");
        return Curve(package, stream, index * AnimationFormats.CurveDescriptionSize);
    }

    /// <summary>The curve's value at a time.</summary>
    /// <param name="seconds">Animation time.</param>
    /// <returns>The value.</returns>
    public float At(float seconds)
    {
        int next = Array.FindIndex(_times, time => time > seconds);
        if (next <= 0)
        {
            return next == 0 ? _values[0] : _values[^1];
        }

        float share = (seconds - _times[next - 1]) / (_times[next] - _times[next - 1]);
        return _values[next - 1] + ((_values[next] - _values[next - 1]) * share);
    }

    // The keys follow the descriptions, so the first curve's keys start where the descriptions end.
    private static int Curves(ReadOnlySpan<byte> stream)
    {
        int keys = ExportBytes.Int32(stream, AnimationFormats.CurveKeyOffsetOffset);
        return keys > 0 && keys % AnimationFormats.CurveDescriptionSize == 0
            ? keys / AnimationFormats.CurveDescriptionSize
            : throw new InvalidDataException("The curve descriptions do not end where the first curve's keys start");
    }

    // The place of a curve in the sequence's list of curve names: a count, then that many names.
    private static int? IndexOf(CookedPackage package, int start, int length, int count, string name)
    {
        const int NameSize = 8;
        for (int at = start; at + sizeof(int) + (count * NameSize) <= start + length; at++)
        {
            if (package.ReadInt32(at) != count)
            {
                continue;
            }

            int first = at + sizeof(int);
            int[] names = [.. Enumerable.Range(0, count).Select(curve => first + (curve * NameSize))];
            if (!names.All(package.IsName))
            {
                continue;
            }

            string[] listed = [.. names.Select(package.ReadName)];
            int index = Array.FindIndex(listed, entry => entry.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (index >= 0 && listed.Distinct(StringComparer.OrdinalIgnoreCase).Count() == count)
            {
                return index;
            }
        }

        return null;
    }

    private static FloatCurveReader Curve(CookedPackage package, ReadOnlySpan<byte> stream, int description)
    {
        byte format = ExportBytes.Byte(stream, description);
        if (format == AnimationFormats.ConstantCurve)
        {
            return new FloatCurveReader([0], [ExportBytes.Single(stream, description + AnimationFormats.CurveKeyCountOffset)]);
        }

        if (format != AnimationFormats.LinearCurve || ExportBytes.Byte(stream, description + 1) != AnimationFormats.SingleKeyTimes)
        {
            throw new InvalidDataException($"{package.Name}: curve key format {format}/{ExportBytes.Byte(stream, description + 1)} is not supported");
        }

        int count = ExportBytes.Int32(stream, description + AnimationFormats.CurveKeyCountOffset);
        int keys = ExportBytes.Int32(stream, description + AnimationFormats.CurveKeyOffsetOffset);
        return new FloatCurveReader(Singles(stream, keys, count), Singles(stream, keys + (count * sizeof(float)), count));
    }

    private static float[] Singles(ReadOnlySpan<byte> stream, int at, int count)
    {
        float[] values = new float[count];
        for (int i = 0; i < count; i++)
        {
            values[i] = BinaryPrimitives.ReadSingleLittleEndian(stream[(at + (i * sizeof(float)))..]);
        }

        return values;
    }
}
