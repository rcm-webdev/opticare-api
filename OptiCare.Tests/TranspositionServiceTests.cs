using OptiCare.Api.Models;
using OptiCare.Api.Services;
using Xunit;

namespace OptiCare.Tests;

/// <summary>
/// Unit tests for the pure transposition logic. No web host, no database, just
/// the math, exactly the seam I designed the service interface to expose.
/// </summary>
public class TranspositionServiceTests
{
    private readonly ITranspositionService _service = new TranspositionService();

    [Fact]
    public void Transpose_FlipsCylinderSign_AndAddsToSphere()
    {
        var input = new Prescription { Sphere = -2.00, Cylinder = -1.50, Axis = 90 };

        var result = _service.Transpose(input);

        Assert.Equal(-3.50, result.Sphere); // -2.00 + (-1.50)
        Assert.Equal(1.50, result.Cylinder); // sign flipped
        Assert.Equal(180, result.Axis); // (90 + 90) % 180 -> 0 -> wrapped to 180
    }

    [Fact]
    public void Transpose_WrapsAxisWithin1To180()
    {
        var input = new Prescription { Sphere = 1.00, Cylinder = 0.75, Axis = 45 };

        var result = _service.Transpose(input);

        Assert.Equal(135, result.Axis); // 45 + 90
    }

    [Fact]
    public void Transpose_AxisAt180_WrapsTo90()
    {
        var input = new Prescription { Sphere = 0, Cylinder = -0.25, Axis = 180 };

        var result = _service.Transpose(input);

        Assert.Equal(90, result.Axis); // (180 + 90) % 180 = 90
    }

    [Fact]
    public void Transpose_IsReversible_AppliedTwiceReturnsOriginal()
    {
        var input = new Prescription { Sphere = -2.00, Cylinder = -1.50, Axis = 30 };

        var once = _service.Transpose(input);
        var twice = _service.Transpose(once);

        Assert.Equal(input.Sphere, twice.Sphere);
        Assert.Equal(input.Cylinder, twice.Cylinder);
        Assert.Equal(input.Axis, twice.Axis);
    }
}
