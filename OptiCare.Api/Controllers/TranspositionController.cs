using Microsoft.AspNetCore.Mvc;
using OptiCare.Api.Models;
using OptiCare.Api.Services;

namespace OptiCare.Api.Controllers;

/// <summary>
/// Exposes the optometric transposition operation as a stateless REST endpoint.
/// The controller is intentionally thin: it validates input and delegates the
/// math to <see cref="ITranspositionService"/>, which is injected via the
/// built-in DI container.
/// </summary>
[ApiController]
[Route("api/transpositions")]
public class TranspositionController : ControllerBase
{
    private readonly ITranspositionService _transposition;

    public TranspositionController(ITranspositionService transposition)
    {
        _transposition = transposition;
    }

    // POST /api/transpositions
    [HttpPost]
    public ActionResult<Prescription> Transpose(Prescription input)
    {
        var result = _transposition.Transpose(input);
        return Ok(result);
    }
}
