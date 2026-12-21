using Microsoft.AspNetCore.Mvc;

namespace JobAgents.Api.Controllers;

[Route("api/diagnostics")]
[ApiController]
public class DiagnosticsController(IWebHostEnvironment env) : ControllerBase
{
    private readonly IWebHostEnvironment _env = env;

    // TEMPORARY: learning aid for step 1.2 part E. Remove by step 1.5.
    [HttpGet("throw")]
    public IActionResult GetDiagnostics()
    {
        if (!_env.IsDevelopment())
        {
            return NotFound();
        }

        throw new InvalidOperationException("Diagnostics information is not available.");
    }
}
