using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Interfaces;

namespace RamziBazaz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HotelsController : ControllerBase
{
    private readonly IHotelRepository _repo;
    private readonly IMapper _mapper;

    public HotelsController(IHotelRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    // -------------------------
    // GET: api/hotels
    // -------------------------
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<HotelDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<HotelDto>>>> GetAll()
    {
        var hotels = await _repo.GetAllAsync();                 // Entities
        var dtoList = _mapper.Map<List<HotelDto>>(hotels);      // DTOs

        // Return 200 with empty list if none (best practice)
        return Ok(ApiResponse<IReadOnlyList<HotelDto>>.Ok(dtoList));
    }

    // -------------------------
    // GET: api/hotels/by-city/{cityId}
    // -------------------------
    [HttpGet("by-city/{cityId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<HotelDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<HotelDto>>>> GetByCity(Guid cityId)
    {
        var hotels = await _repo.GetByCityIdAsync(cityId);       // Entities (should be empty list, not null)
        var dtoList = _mapper.Map<List<HotelDto>>(hotels);

        return Ok(ApiResponse<IReadOnlyList<HotelDto>>.Ok(dtoList));
    }

    // -------------------------
    // GET: api/hotels/{id}
    // -------------------------
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<HotelDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<HotelDto>>> GetById(Guid id)
    {
        var hotel = await _repo.GetByIdAsync(id);

        if (hotel == null)
            return NotFound(ApiResponse<object>.Fail("Hotel not found", "NOT_FOUND"));

        var dto = _mapper.Map<HotelDto>(hotel);
        return Ok(ApiResponse<HotelDto>.Ok(dto));
    }

    // -------------------------
    // POST: api/hotels
    // -------------------------
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<HotelDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<HotelDto>>> Add([FromBody] HotelDto dto)
    {
        // If you have validations on HotelDto, [ApiController] will auto-return 400.
        // If you customized InvalidModelStateResponseFactory to ApiResponse, it will be consistent.

        var hotel = _mapper.Map<Hotel>(dto);

        var created = await _repo.AddAsync(hotel);

        var createdDto = _mapper.Map<HotelDto>(created);

        // 201 Created + Location header + wrapped body
        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse<HotelDto>.Ok(createdDto, "Hotel created successfully")
        );
    }

    // -------------------------
    // PUT: api/hotels/{id}
    // -------------------------
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<HotelDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<HotelDto>>> Update(Guid id, [FromBody] HotelDto dto)
    {
        var hotel = await _repo.GetByIdAsync(id);

        if (hotel == null)
            return NotFound(ApiResponse<object>.Fail("Hotel not found", "NOT_FOUND"));

        // Ensure the DTO id matches route id
        dto.Id = id;

        // Map into existing entity
        _mapper.Map(dto, hotel);

        await _repo.UpdateAsync(hotel);

        // Return updated dto (helpful for frontend)
        var updatedDto = _mapper.Map<HotelDto>(hotel);

        return Ok(ApiResponse<HotelDto>.Ok(updatedDto, "Hotel updated successfully"));
    }

    // -------------------------
    // DELETE: api/hotels/{id}
    // -------------------------
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
    {
        // Your current SoftDeleteAsync returns void, so to be correct we check existence first.
        var hotel = await _repo.GetByIdAsync(id);

        if (hotel == null)
            return NotFound(ApiResponse<object>.Fail("Hotel not found", "NOT_FOUND"));

        await _repo.SoftDeleteAsync(id);

        return Ok(ApiResponse<object>.Ok(null, "Hotel deleted successfully"));
    }
}
