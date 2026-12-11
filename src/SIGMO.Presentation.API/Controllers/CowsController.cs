using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGMO.Core.Application.DTOs.Cows;
using SIGMO.Core.Application.Services;

namespace SIGMO.Presentation.API.Controllers;

[ApiController]
[Authorize]
[Route("api/cows")]
[Produces("application/json")]
public sealed class CowsController : ControllerBase
{
    private readonly ICowService _cowService;

    public CowsController(ICowService cowService)
    {
        _cowService = cowService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CowDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CowDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _cowService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CowDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CowDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _cowService.GetByIdAsync(id, cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType(typeof(CowDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CowDto>> Create(
        [FromBody] CreateCowRequest request,
        CancellationToken cancellationToken)
    {
        var cow = await _cowService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = cow.Id }, cow);
    }

    /// <summary>Inicia o finaliza el retiro sanitario de leche de una vaca.</summary>
    [HttpPatch("{id:guid}/withholding")]
    [ProducesResponseType(typeof(CowDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CowDto>> SetMilkWithholding(
        Guid id,
        [FromBody] SetMilkWithholdingRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _cowService.SetMilkWithholdingAsync(id, request, cancellationToken));
    }
}
