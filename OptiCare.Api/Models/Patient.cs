using System.ComponentModel.DataAnnotations;

namespace OptiCare.Api.Models;

/// <summary>
/// A patient record. Mirrors the kind of domain entity a healthcare portal
/// would expose, kept intentionally minimal for this demo.
/// </summary>
public class Patient
{
    public int Id { get; set; }

    [Required]
    [StringLength(120, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public DateOnly DateOfBirth { get; set; }
}
