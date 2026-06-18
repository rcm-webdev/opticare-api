using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OptiCare.Api.Data;
using OptiCare.Api.Models;

namespace OptiCare.Api.Controllers;

/// <summary>
/// REST endpoints for the Patient resource. Follows the conventions from the
/// healthcare-microservices article: plural noun resource, proper HTTP verbs,
/// and meaningful status codes (200 / 201 / 204 / 400 / 404).
/// </summary>
[ApiController]
[Route("api/patients")]
public class PatientsController : ControllerBase
{
    private readonly PatientDbContext _db;

    public PatientsController(PatientDbContext db)
    {
        _db = db;
    }

    // GET /api/patients
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Patient>>> GetPatients()
    {
        var patients = await _db.Patients.AsNoTracking().ToListAsync();
        return Ok(patients);
    }

    // GET /api/patients/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Patient>> GetPatient(int id)
    {
        var patient = await _db.Patients.FindAsync(id);
        return patient is null ? NotFound() : Ok(patient);
    }

    // POST /api/patients
    [HttpPost]
    public async Task<ActionResult<Patient>> CreatePatient(Patient patient)
    {
        // ModelState validation runs automatically via [ApiController],
        // returning 400 on invalid input before we reach this point.
        patient.Id = 0; // never trust a client-supplied id
        _db.Patients.Add(patient);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetPatient), new { id = patient.Id }, patient);
    }

    // PUT /api/patients/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePatient(int id, Patient updated)
    {
        var existing = await _db.Patients.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.Name = updated.Name;
        existing.Email = updated.Email;
        existing.DateOfBirth = updated.DateOfBirth;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/patients/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePatient(int id)
    {
        var existing = await _db.Patients.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        _db.Patients.Remove(existing);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
