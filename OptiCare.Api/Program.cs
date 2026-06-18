using Microsoft.EntityFrameworkCore;
using OptiCare.Api.Data;
using OptiCare.Api.Models;
using OptiCare.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Service registration (dependency injection) ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core with an in-memory provider so the demo runs with zero external
// infrastructure. Swapping to SQL Server / Postgres is a one-line change here.
builder.Services.AddDbContext<PatientDbContext>(options =>
    options.UseInMemoryDatabase("OptiCare"));

// The transposition logic is registered as a service so it can be injected
// into the controller and unit-tested in isolation.
builder.Services.AddScoped<ITranspositionService, TranspositionService>();

var app = builder.Build();

// --- HTTP pipeline ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

// Lightweight health endpoint, a common microservices convention.
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

// Seed a couple of demo patients so reviewers see data immediately.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PatientDbContext>();
    if (!db.Patients.Any())
    {
        db.Patients.AddRange(
            new Patient { Name = "Ada Lovelace", Email = "ada@opticare.demo", DateOfBirth = new DateOnly(1980, 4, 12) },
            new Patient { Name = "Grace Hopper", Email = "grace@opticare.demo", DateOfBirth = new DateOnly(1975, 9, 9) }
        );
        db.SaveChanges();
    }
}

app.Run();

// Exposed so the integration test project (WebApplicationFactory) can reference
// the entry-point assembly.
public partial class Program { }
