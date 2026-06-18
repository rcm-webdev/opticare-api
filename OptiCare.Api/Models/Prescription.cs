using System.ComponentModel.DataAnnotations;

namespace OptiCare.Api.Models;

/// <summary>
/// An eyeglass prescription expressed as sphere / cylinder / axis.
/// This is the input to the optometric transposition operation.
/// </summary>
public class Prescription
{
    /// <summary>Spherical power, in diopters (e.g. -2.00).</summary>
    [Range(-30, 30)]
    public double Sphere { get; set; }

    /// <summary>Cylindrical power, in diopters (e.g. -1.50).</summary>
    [Range(-30, 30)]
    public double Cylinder { get; set; }

    /// <summary>Axis, in degrees. Valid optometric range is 1 to 180.</summary>
    [Range(1, 180)]
    public int Axis { get; set; }
}
