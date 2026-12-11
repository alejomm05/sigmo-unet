using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGMO.Core.Application.DTOs.Farms;
using SIGMO.Core.Application.Services;

namespace SIGMO.Presentation.API.Controllers;

[ApiController]
[Authorize]
[Route("api/farms")]
[Produces("application/json")]
public sealed class FarmsController : ControllerBase
{
    private readonly IFarmService _farmService;

    public FarmsController(IFarmService farmService)
    {
        _farmService = farmService;
    }

    /// <summary>Devuelve la finca resuelta a partir del tenant de la petición.</summary>
    [HttpGet("current")]
    [ProducesResponseType(typeof(FarmDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FarmDto>> GetCurrent(CancellationToken cancellationToken)
    {
        return Ok(await _farmService.GetCurrentAsync(cancellationToken));
    }
}
