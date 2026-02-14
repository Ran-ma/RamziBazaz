using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Enums;
using RamziBazaz.Core.Interfaces;

namespace RamziBazaz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly IRepository<User> _users;
    private readonly IRepository<Hotel> _hotels;
    private readonly IMarketRepository _markets;
    private readonly IReviewRepository _repo;
    private readonly IMapper _mapper;

    public ReviewsController(
        IReviewRepository reviewRepository,
        IRepository<User> users,
        IRepository<Hotel> hotels,
        IMarketRepository markets,
        IMapper mapper)
    {
        _repo = reviewRepository;
        _users = users;
        _hotels = hotels;
        _markets = markets;
        _mapper = mapper;
    }

    // =========================
    // Admin: list all reviews
    // GET: api/reviews/admin
    // =========================
    [HttpGet("admin")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ReviewDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ReviewDto>>>> AdminList()
    {
        var reviews = await _repo.GetAllForAdminAsync();
        var dtoList = _mapper.Map<List<ReviewDto>>(reviews);

        return Ok(ApiResponse<IReadOnlyList<ReviewDto>>.Ok(dtoList));
    }

    // =========================
    // Public: get review by id
    // GET: api/reviews/{id}
    // =========================
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ReviewDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<ReviewDto>>> GetById(Guid id)
    {
        var review = await _repo.GetByIdAsync(id);

        if (review == null || review.IsDeleted)
            return NotFound(ApiResponse<object>.Fail("Review not found", "NOT_FOUND"));

        var dto = _mapper.Map<ReviewDto>(review);
        return Ok(ApiResponse<ReviewDto>.Ok(dto));
    }

    // =========================
    // Public: list reviews by entity
    // GET: api/reviews/by-entity?entityType=Hotel&entityId=GUID
    // =========================
    [HttpGet("by-entity")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ReviewDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ReviewDto>>>> GetByEntity(
        [FromQuery] ReviewEntityType entityType,
        [FromQuery] Guid entityId)
    {
        // Recommended: add this to IReviewRepository for performance:
        // Task<IReadOnlyList<Review>> GetVisibleByEntityAsync(ReviewEntityType type, Guid entityId);
        var reviews = await _repo.GetVisibleByEntityAsync(entityType, entityId);

        var dtoList = _mapper.Map<List<ReviewDto>>(reviews);
        return Ok(ApiResponse<IReadOnlyList<ReviewDto>>.Ok(dtoList));
    }

    // =========================
    // Create review
    // POST: api/reviews
    // =========================
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ReviewDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<ReviewDto>>> Add([FromBody] ReviewDto dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            return BadRequest(ApiResponse<object>.Fail("Rating must be between 1 and 5.", "INVALID_RATING"));

        // User must exist
        var user = await _users.GetByIdAsync(dto.UserId);
        if (user == null)
            return BadRequest(ApiResponse<object>.Fail("User not found.", "USER_NOT_FOUND"));

        // Target entity exists
        var exists = await EntityExists(dto.EntityType, dto.EntityId);
        if (!exists)
            return BadRequest(ApiResponse<object>.Fail("Target entity not found.", "TARGET_NOT_FOUND"));

        var review = _mapper.Map<Review>(dto);

        var created = await _repo.AddAsync(review);
        var createdDto = _mapper.Map<ReviewDto>(created);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse<ReviewDto>.Ok(createdDto, "Review created successfully")
        );
    }

    // =========================
    // Update review
    // PUT: api/reviews/{id}
    // =========================
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ReviewDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<ReviewDto>>> Update(Guid id, [FromBody] ReviewDto dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            return BadRequest(ApiResponse<object>.Fail("Rating must be between 1 and 5.", "INVALID_RATING"));

        var review = await _repo.GetByIdAsync(id);

        if (review == null || review.IsDeleted)
            return NotFound(ApiResponse<object>.Fail("Review not found", "NOT_FOUND"));

        dto.Id = id;
        _mapper.Map(dto, review);

        await _repo.UpdateAsync(review);

        var updatedDto = _mapper.Map<ReviewDto>(review);
        return Ok(ApiResponse<ReviewDto>.Ok(updatedDto, "Review updated successfully"));
    }

    // =========================
    // Admin: hide/unhide review
    // PUT: api/reviews/{id}/moderate
    // =========================
    [HttpPut("{id:guid}/moderate")]
    [ProducesResponseType(typeof(ApiResponse<ReviewDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<ReviewDto>>> Moderate(Guid id, [FromBody] ReviewDto dto)
    {
        var review = await _repo.GetByIdAsync(id);

        if (review == null || review.IsDeleted)
            return NotFound(ApiResponse<object>.Fail("Review not found", "NOT_FOUND"));

        review.IsHidden = dto.IsHidden;

        // (optional) map other fields if you allow moderation to edit text, etc.
        dto.Id = id;
        _mapper.Map(dto, review);

        await _repo.UpdateAsync(review);

        var updatedDto = _mapper.Map<ReviewDto>(review);
        return Ok(ApiResponse<ReviewDto>.Ok(updatedDto, "Review moderated successfully"));
    }

    // =========================
    // Delete review (soft delete)
    // DELETE: api/reviews/{id}
    // =========================
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
    {
        var deleted = await _repo.SoftDeleteAsync(id);

        if (!deleted)
            return NotFound(ApiResponse<object>.Fail("Review not found", "NOT_FOUND"));

        return Ok(ApiResponse<object>.Ok(null, "Review deleted successfully"));
    }

    private async Task<bool> EntityExists(ReviewEntityType type, Guid entityId)
    {
        switch (type)
        {
            case ReviewEntityType.Hotel:
                return await _hotels.GetByIdAsync(entityId) != null;

            case ReviewEntityType.Market:
                return await _markets.GetByIdAsync(entityId) != null;

            case ReviewEntityType.Supplier:
            case ReviewEntityType.Restaurant:
                return true;

            default:
                return false;
        }
    }
}
