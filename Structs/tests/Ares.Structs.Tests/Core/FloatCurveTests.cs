using Ares.Structs.Core.Assets;

namespace Ares.Structs.Tests.Core;

public sealed class FloatCurveTests
{
    [Fact]
    public void Evaluate_NanTime_ReturnsFallbackInsteadOfThrowingOrPropagatingNan()
    {
        FloatCurveKey single = new(0, 10, CurveInterpolation.Linear, 0, 0);
        Assert.Equal(42, FloatCurve.Evaluate([single], double.NaN, 42));

        FloatCurveKey[] linear =
        [
            new(0, 0, CurveInterpolation.Linear, 0, 0),
            new(1, 10, CurveInterpolation.Linear, 0, 0),
        ];
        Assert.Equal(42, FloatCurve.Evaluate(linear, double.NaN, 42));

        FloatCurveKey[] cubic =
        [
            new(0, 0, CurveInterpolation.Cubic, 1, 1),
            new(1, 10, CurveInterpolation.Cubic, 1, 1),
        ];
        Assert.Equal(42, FloatCurve.Evaluate(cubic, double.NaN, 42));
    }

    [Fact]
    public void Evaluate_InfinityAndSingleKey_ClampsToBoundaryValues()
    {
        FloatCurveKey single = new(2, 7, CurveInterpolation.Linear, 0, 0);
        Assert.Equal(7, FloatCurve.Evaluate([single], double.NegativeInfinity, 99));
        Assert.Equal(7, FloatCurve.Evaluate([single], 1, 99));
        Assert.Equal(7, FloatCurve.Evaluate([single], 2, 99));
        Assert.Equal(7, FloatCurve.Evaluate([single], 3, 99));
        Assert.Equal(7, FloatCurve.Evaluate([single], double.PositiveInfinity, 99));

        FloatCurveKey[] keys =
        [
            new(0, 3, CurveInterpolation.Linear, 0, 0),
            new(4, 11, CurveInterpolation.Linear, 0, 0),
        ];
        Assert.Equal(3, FloatCurve.Evaluate(keys, double.NegativeInfinity, 99));
        Assert.Equal(7, FloatCurve.Evaluate(keys, 2, 99));
        Assert.Equal(11, FloatCurve.Evaluate(keys, double.PositiveInfinity, 99));
    }

    [Fact]
    public void Evaluate_EmptyKeys_ReturnsFallback()
    {
        Assert.Equal(-5, FloatCurve.Evaluate([], 1.5, -5));
    }
}
