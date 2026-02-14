using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Interfaces;

namespace RamziBazaz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CitiesController : ControllerBase
{
    private readonly ICityRepository _repo;
    private readonly IMapper _mapper;

    public CitiesController(ICityRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    // =========================
    // GET: api/cities
    // =========================
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<CityDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CityDto>>>> GetAll()
    {
        var cities = await _repo.GetAllAsync();            // Entities
        var dtoList = _mapper.Map<List<CityDto>>(cities);  // DTOs

        return Ok(ApiResponse<IReadOnlyList<CityDto>>.Ok(dtoList));
    }

    // =========================
    // GET: api/cities/{id}
    // =========================
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<CityDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<CityDto>>> GetById(Guid id)
    {
        var city = await _repo.GetByIdAsync(id);

        if (city == null)
            return NotFound(ApiResponse<object>.Fail("City not found", "NOT_FOUND"));

        var dto = _mapper.Map<CityDto>(city);
        return Ok(ApiResponse<CityDto>.Ok(dto));
    }

    // =========================
    // GET: api/cities/by-slug/{slug}
    // =========================
    [HttpGet("by-slug/{slug}")]
    [ProducesResponseType(typeof(ApiResponse<CityDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<CityDto>>> GetBySlug(string slug)
    {
        var city = await _repo.GetBySlugAsync(slug);

        if (city == null)
            return NotFound(ApiResponse<object>.Fail("City not found", "NOT_FOUND"));

        var dto = _mapper.Map<CityDto>(city);
        return Ok(ApiResponse<CityDto>.Ok(dto));
    }

    // =========================
    // POST: api/cities
    // =========================
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CityDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<CityDto>>> Create([FromBody] CityDto dto)
    {
        var city = _mapper.Map<City>(dto);

        // optional: ensure slug normalized
        if (!string.IsNullOrWhiteSpace(city.Slug))
            city.Slug = city.Slug.Trim().ToLowerInvariant();

        var created = await _repo.AddAsync(city);
        var createdDto = _mapper.Map<CityDto>(created);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse<CityDto>.Ok(createdDto, "City created successfully")
        );
    }

    // =========================
    // PUT: api/cities/{id}
    // =========================
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<CityDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<CityDto>>> Update(Guid id, [FromBody] CityDto dto)
    {
        var city = await _repo.GetByIdAsync(id);

        if (city == null)
            return NotFound(ApiResponse<object>.Fail("City not found", "NOT_FOUND"));

        dto.Id = id;
        _mapper.Map(dto, city);

        // optional: ensure slug normalized after mapping
        if (!string.IsNullOrWhiteSpace(city.Slug))
            city.Slug = city.Slug.Trim().ToLowerInvariant();

        await _repo.UpdateAsync(city);

        var updatedDto = _mapper.Map<CityDto>(city);
        return Ok(ApiResponse<CityDto>.Ok(updatedDto, "City updated successfully"));
    }

    // =========================
    // DELETE: api/cities/{id} (Soft delete)
    // =========================
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
    {
        var deleted = await _repo.SoftDeleteAsync(id);

        if (!deleted)
            return NotFound(ApiResponse<object>.Fail("City not found", "NOT_FOUND"));

        return Ok(ApiResponse<object>.Ok(null, "City deleted successfully"));
    }
}
