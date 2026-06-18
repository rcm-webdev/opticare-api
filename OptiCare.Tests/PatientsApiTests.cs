using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using OptiCare.Api.Models;
using Xunit;

namespace OptiCare.Tests;

/// <summary>
/// Integration tests that spin up the real ASP.NET Core pipeline in memory via
/// WebApplicationFactory and exercise the HTTP endpoints end to end. This is the
/// C# analogue of the Playwright/Supertest API tests in my TypeScript projects.
/// </summary>
public class PatientsApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public PatientsApiTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetPatients_ReturnsSeededData()
    {
        var client = _factory.CreateClient();

        var patients = await client.GetFromJsonAsync<List<Patient>>("/api/patients");

        Assert.NotNull(patients);
        Assert.True(patients!.Count >= 2);
    }

    [Fact]
    public async Task CreatePatient_ThenFetchById_RoundTrips()
    {
        var client = _factory.CreateClient();
        var newPatient = new Patient
        {
            Name = "Katherine Johnson",
            Email = "katherine@opticare.demo",
            DateOfBirth = new DateOnly(1970, 8, 26)
        };

        var post = await client.PostAsJsonAsync("/api/patients", newPatient);
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var created = await post.Content.ReadFromJsonAsync<Patient>();
        Assert.NotNull(created);
        Assert.True(created!.Id > 0);

        var fetched = await client.GetFromJsonAsync<Patient>($"/api/patients/{created.Id}");
        Assert.Equal("Katherine Johnson", fetched!.Name);
    }

    [Fact]
    public async Task CreatePatient_WithInvalidEmail_Returns400()
    {
        var client = _factory.CreateClient();
        var bad = new Patient { Name = "Bad Email", Email = "not-an-email", DateOfBirth = new DateOnly(1990, 1, 1) };

        var post = await client.PostAsJsonAsync("/api/patients", bad);

        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
    }

    [Fact]
    public async Task GetPatient_NotFound_Returns404()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/patients/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task TransposeEndpoint_ReturnsTransposedPrescription()
    {
        var client = _factory.CreateClient();
        var rx = new Prescription { Sphere = -2.00, Cylinder = -1.50, Axis = 90 };

        var response = await client.PostAsJsonAsync("/api/transpositions", rx);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<Prescription>();
        Assert.Equal(-3.50, result!.Sphere);
        Assert.Equal(1.50, result.Cylinder);
        Assert.Equal(180, result.Axis);
    }
}
