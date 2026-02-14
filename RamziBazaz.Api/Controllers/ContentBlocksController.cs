using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Interfaces;

namespace RamziBazaz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContentBlocksController : ControllerBase
{
    private readonly IContentBlockRepository _repo;
    private readonly IMapper _mapper;

    public ContentBlocksController(IContentBlockRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    // =========================
    // Public: get enabled blocks for a page
    // GET: api/contentblocks/page/{pageId}
    // =========================
    [HttpGet("page/{pageId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ContentBlockDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ContentBlockDto>>>> GetForPage(Guid pageId)
    {
        var blocks = await _repo.GetByPageAsync(pageId, onlyEnabled: true);
        var dtoList = _mapper.Map<List<ContentBlockDto>>(blocks);

        return Ok(ApiResponse<IReadOnlyList<ContentBlockDto>>.Ok(dtoList));
    }

    // =========================
    // Admin: list all blocks (enabled + disabled)
    // GET: api/contentblocks/admin/page/{pageId}
    // =========================
    [Authorize(Roles = "Admin")]
    [HttpGet("admin/page/{pageId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ContentBlockDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ContentBlockDto>>>> AdminGetForPage(Guid pageId)
    {
        var blocks = await _repo.GetByPageAsync(pageId, onlyEnabled: false);
        var dtoList = _mapper.Map<List<ContentBlockDto>>(blocks);

        return Ok(ApiResponse<IReadOnlyList<ContentBlockDto>>.Ok(dtoList));
    }

    // =========================
    // Admin: get single block (for edit)
    // GET: api/contentblocks/admin/{id}
    // =========================
    //[Authorize(Roles = "Admin")]
    [HttpGet("admin/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ContentBlockUpsertDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<ContentBlockUpsertDto>>> AdminGet(Guid id)
    {
        var model = await _repo.GetByIdAsync(id);

        if (model == null)
            return NotFound(ApiResponse<object>.Fail("Content block not found", "NOT_FOUND"));

        var dto = _mapper.Map<ContentBlockUpsertDto>(model);
        return Ok(ApiResponse<ContentBlockUpsertDto>.Ok(dto));
    }

    // =========================
    // Admin: create block
    // POST: api/contentblocks/admin
    // =========================
    //[Authorize(Roles = "Admin")]
    [HttpPost("admin")]
    [ProducesResponseType(typeof(ApiResponse<ContentBlockUpsertDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<ContentBlockUpsertDto>>> AdminCreate([FromBody] ContentBlockUpsertDto dto)
    {
        var model = _mapper.Map<ContentBlock>(dto);

        var created = await _repo.AddAsync(model);

        await _repo.ResequenceAsync(created.PageId);

        var createdDto = _mapper.Map<ContentBlockUpsertDto>(created);

        // We don't have a public Details endpoint, so returning 201 with body is enough.
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<ContentBlockUpsertDto>.Ok(createdDto, "Content block created successfully"));
    }

    // =========================
    // Admin: update block
    // PUT: api/contentblocks/admin/{id}
    // =========================
    //[Authorize(Roles = "Admin")]
    [HttpPut("admin/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ContentBlockUpsertDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<ContentBlockUpsertDto>>> AdminUpdate(Guid id, [FromBody] ContentBlockUpsertDto dto)
    {
        var model = await _repo.GetByIdAsync(id);

        if (model == null)
            return NotFound(ApiResponse<object>.Fail("Content block not found", "NOT_FOUND"));

        dto.Id = id;
        _mapper.Map(dto, model);

        await _repo.UpdateAsync(model);
        await _repo.ResequenceAsync(model.PageId);

        var updatedDto = _mapper.Map<ContentBlockUpsertDto>(model);
        return Ok(ApiResponse<ContentBlockUpsertDto>.Ok(updatedDto, "Content block updated successfully"));
    }

    // =========================
    // Admin: soft delete block
    // DELETE: api/contentblocks/admin/{id}
    // =========================
    //[Authorize(Roles = "Admin")]
    [HttpDelete("admin/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<object>>> AdminDelete(Guid id)
    {
        // Recommended repo signature: SoftDeleteAsync(id) returns bool and (optionally) the PageId.
        // But we still need PageId to resequence. So we have 2 good options:

        // Option 1 (simple): get entity to know PageId, then soft delete.
        var model = await _repo.GetByIdAsync(id);

        if (model == null)
            return NotFound(ApiResponse<object>.Fail("Content block not found", "NOT_FOUND"));

        var pageId = model.PageId;

        var deleted = await _repo.SoftDeleteAsync(id);
        if (!deleted)
            return NotFound(ApiResponse<object>.Fail("Content block not found", "NOT_FOUND"));

        await _repo.ResequenceAsync(pageId);

        return Ok(ApiResponse<object>.Ok(null, "Content block deleted successfully"));
    }
}
