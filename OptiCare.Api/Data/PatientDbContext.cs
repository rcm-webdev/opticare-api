using Microsoft.EntityFrameworkCore;
using OptiCare.Api.Models;

namespace OptiCare.Api.Data;

/// <summary>
/// EF Core context for the Patient service. Conceptually this is the same role
/// Prisma plays in my TypeScript apps: a typed gateway to the data store.
/// The "database per service" pattern from microservices means this context
/// owns only the Patients table and nothing else.
/// </summary>
public class PatientDbContext : DbContext
{
    public PatientDbContext(DbContextOptions<PatientDbContext> options)
        : base(options)
    {
    }

    public DbSet<Patient> Patients => Set<Patient>();
}
