using Microsoft.AspNetCore.Mvc;
using PositionApi.Models;
using PositionApi.Services;

namespace PositionApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PositionsController : ControllerBase
{
    private readonly IPositionService _service;
    private readonly ILogger<PositionsController> _logger;

    public PositionsController(
        IPositionService service,
        ILogger<PositionsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Position>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var data = await _service.GetAllAsync(ct);
        return Ok(data);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Position), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Add(Position position, CancellationToken ct)
    {

        var created = await _service.AddAsync(position, ct);

        if (!created)
        {
            return Conflict(new
            {
                message = $"A position named '{position.Name}' already exists."
            });
        }

        return CreatedAtAction(nameof(GetAll), null, position);
    }

    [HttpGet("{name}/distance")]
    [ProducesResponseType(typeof(IReadOnlyList<DistanceResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDistance(string name, CancellationToken ct)
    {
        var result = await _service.GetDistancesAsync(name, ct);

        if (result is null)
        {
            return NotFound(new
            {
                message = $"Position '{name}' was not found."
            });
        }

        return Ok(result);
    }
}