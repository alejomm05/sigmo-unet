using Microsoft.AspNetCore.Mvc;
using SIGMO.Core.Application.Interfaces;

namespace SIGMO.Presentation.API.Controllers;

/// <summary>Endpoints de diagnóstico y verificación de tenant.</summary>
[ApiController]
[Route("api/diagnostics")]
[Produces("application/json")]
public sealed class DiagnosticsController : ControllerBase
{
    private readonly ITenantProvider _tenantProvider;
    private readonly IWebHostEnvironment _environment;

    public DiagnosticsController(ITenantProvider tenantProvider, IWebHostEnvironment environment)
    {
        _tenantProvider = tenantProvider;
        _environment = environment;
    }

    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Health()
    {
        return Ok(new
        {
            status = "healthy",
            service = "SIGMO.Presentation.API",
            version = "1.0.0",
            environment = _environment.EnvironmentName,
            farmId = _tenantProvider.FarmId,
            framework = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
            timestamp = DateTime.UtcNow
        });
    }
}
