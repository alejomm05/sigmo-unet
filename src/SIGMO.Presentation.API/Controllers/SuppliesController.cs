using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGMO.Core.Application.DTOs.Supplies;
using SIGMO.Core.Application.Services;

namespace SIGMO.Presentation.API.Controllers;

[ApiController]
[Authorize]
[Route("api/supplies")]
[Produces("application/json")]
public sealed class SuppliesController : ControllerBase
{
    private readonly ISupplyService _supplyService;

    public SuppliesController(ISupplyService supplyService)
    {
        _supplyService = supplyService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SupplyDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SupplyDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _supplyService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(SupplyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SupplyDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _supplyService.GetByIdAsync(id, cancellationToken));
    }

    /// <summary>
    /// Descuenta stock de un insumo. Si la cantidad supera el disponible responde
    /// HTTP 400 con <see cref="SIGMO.Core.Domain.Exceptions.InsufficientStockException"/>.
    /// </summary>
    [HttpPost("{id:guid}/consume")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(SupplyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SupplyDto>> Consume(
        Guid id,
        [FromBody] ConsumeSupplyRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _supplyService.ConsumeAsync(id, request, cancellationToken));
    }
}
