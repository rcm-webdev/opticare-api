using OptiCare.Api.Models;

namespace OptiCare.Api.Services;

/// <summary>
/// Pure, dependency-free transposition logic. This is the C# port of the
/// shared transpose utility from my TypeScript project "transposerx".
/// Keeping it as an injectable service (behind <see cref="ITranspositionService"/>)
/// means the controller stays thin and the math is unit-testable in isolation.
/// </summary>
public interface ITranspositionService
{
    Prescription Transpose(Prescription input);
}

public class TranspositionService : ITranspositionService
{
    /// <summary>
    /// Applies the standard optometric transposition formula:
    ///   newSphere   = sphere + cylinder
    ///   newCylinder = cylinder * -1   (sign is flipped)
    ///   newAxis     = (axis + 90) wrapped into the 1..180 range
    /// This converts a prescription between minus-cylinder and plus-cylinder form.
    /// </summary>
    public Prescription Transpose(Prescription input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var newAxis = (input.Axis + 90) % 180;
        if (newAxis == 0)
        {
            newAxis = 180;
        }

        return new Prescription
        {
            Sphere = Math.Round(input.Sphere + input.Cylinder, 2),
            Cylinder = Math.Round(input.Cylinder * -1, 2),
            Axis = newAxis
        };
    }
}
