using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Interfaces;

namespace RamziBazaz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MarketsController : ControllerBase
{
    private readonly IMarketRepository _repo;
    private readonly IMapper _mapper;

    public MarketsController(IMarketRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    // =========================
    // GET: api/markets
    // =========================
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<MarketDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<MarketDto>>>> GetAll()
    {
        var markets = await _repo.GetAllAsync();             // Entities
        var dtoList = _mapper.Map<List<MarketDto>>(markets); // DTOs

        return Ok(ApiResponse<IReadOnlyList<MarketDto>>.Ok(dtoList));
    }

    // =========================
    // GET: api/markets/by-city/{cityId}
    // =========================
    [HttpGet("by-city/{cityId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<MarketDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<MarketDto>>>> GetByCity(Guid cityId)
    {
        var markets = await _repo.GetByCityIdAsync(cityId);  // Entities
        var dtoList = _mapper.Map<List<MarketDto>>(markets); // DTOs

        // Return 200 even if empty
        return Ok(ApiResponse<IReadOnlyList<MarketDto>>.Ok(dtoList));
    }

    // =========================
    // GET: api/markets/{id}
    // =========================
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<MarketDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<MarketDto>>> GetById(Guid id)
    {
        var market = await _repo.GetByIdAsync(id);

        if (market == null)
            return NotFound(ApiResponse<object>.Fail("Market not found", "NOT_FOUND"));

        var dto = _mapper.Map<MarketDto>(market);
        return Ok(ApiResponse<MarketDto>.Ok(dto));
    }

    // =========================
    // POST: api/markets
    // =========================
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<MarketDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<MarketDto>>> Add([FromBody] MarketDto dto)
    {
        var market = _mapper.Map<Market>(dto);

        var created = await _repo.AddAsync(market);
        var createdDto = _mapper.Map<MarketDto>(created);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse<MarketDto>.Ok(createdDto, "Market created successfully")
        );
    }

    // =========================
    // PUT: api/markets/{id}
    // =========================
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<MarketDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<MarketDto>>> Update(Guid id, [FromBody] MarketDto dto)
    {
        var market = await _repo.GetByIdAsync(id);

        if (market == null)
            return NotFound(ApiResponse<object>.Fail("Market not found", "NOT_FOUND"));

        dto.Id = id;
        _mapper.Map(dto, market);

        await _repo.UpdateAsync(market);

        var updatedDto = _mapper.Map<MarketDto>(market);
        return Ok(ApiResponse<MarketDto>.Ok(updatedDto, "Market updated successfully"));
    }

    // =========================
    // DELETE: api/markets/{id} (Soft delete)
    // =========================
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
    {
        var deleted = await _repo.SoftDeleteAsync(id);

        if (!deleted)
            return NotFound(ApiResponse<object>.Fail("Market not found", "NOT_FOUND"));

        return Ok(ApiResponse<object>.Ok(null, "Market deleted successfully"));
    }
}
