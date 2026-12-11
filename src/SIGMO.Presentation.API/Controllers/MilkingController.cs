using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGMO.Core.Application.DTOs.Milking;
using SIGMO.Core.Application.Services;

namespace SIGMO.Presentation.API.Controllers;

[ApiController]
[Authorize]
[Route("api/milking")]
[Produces("application/json")]
public sealed class MilkingController : ControllerBase
{
    private readonly IMilkingService _milkingService;

    public MilkingController(IMilkingService milkingService)
    {
        _milkingService = milkingService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<MilkingRecordDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MilkingRecordDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _milkingService.GetAllAsync(cancellationToken));
    }

    /// <summary>
    /// Registra un ordeño. Rechaza vacas en retiro antibiótico con
    /// <see cref="SIGMO.Core.Domain.Exceptions.SanitaryWithholdException"/> (HTTP 400).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(MilkingRecordDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MilkingRecordDto>> Register(
        [FromBody] CreateMilkingRequest request,
        CancellationToken cancellationToken)
    {
        var record = await _milkingService.RegisterAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, record);
    }
}
