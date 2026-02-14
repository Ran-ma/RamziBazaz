using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Interfaces;

namespace RamziBazaz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContentPagesController : ControllerBase
{
    private readonly IContentPageRepository _repo;
    private readonly IContentBlockRepository _blockRepo;
    private readonly IMapper _mapper;

    public ContentPagesController(IContentPageRepository repo, IMapper mapper, IContentBlockRepository blockRepo)
    {
        _repo = repo;
        _mapper = mapper;
        _blockRepo = blockRepo;
    }

    // =========================
    // Admin: list by section (published + draft)
    // GET: api/contentpages/admin/city/{cityId}/section/{section}
    // =========================
    [HttpGet("admin/city/{cityId:guid}/section/{section}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ContentPageDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ContentPageDto>>>> AdminListBySection(Guid cityId, string section)
    {
        var pages = await _repo.GetByCitySectionAsync(cityId, section, onlyPublished: false);
        var dtoList = _mapper.Map<List<ContentPageDto>>(pages);

        return Ok(ApiResponse<IReadOnlyList<ContentPageDto>>.Ok(dtoList));
    }

    // =========================
    // Public: list pages for a city section (navigation)
    // GET: api/contentpages/city/{cityId}/section/{section}
    // =========================
    [HttpGet("city/{cityId:guid}/section/{section}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ContentPageDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ContentPageDto>>>> GetSection(Guid cityId, string section)
    {
        var pages = await _repo.GetByCitySectionAsync(cityId, section, onlyPublished: true);
        var dtoList = _mapper.Map<List<ContentPageDto>>(pages);

        return Ok(ApiResponse<IReadOnlyList<ContentPageDto>>.Ok(dtoList));
    }

    // =========================
    // Admin: list all pages for city
    // GET: api/contentpages/admin/city/{cityId}
    // =========================
    [HttpGet("admin/city/{cityId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ContentPageDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ContentPageDto>>>> AdminList(Guid cityId)
    {
        var pages = await _repo.GetByCityAsync(cityId, onlyPublished: false);
        var dtoList = _mapper.Map<List<ContentPageDto>>(pages);

        return Ok(ApiResponse<IReadOnlyList<ContentPageDto>>.Ok(dtoList));
    }

    // =========================
    // Admin: get page by id (for edit)
    // GET: api/contentpages/admin/{id}
    // =========================
    [HttpGet("admin/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ContentPageUpsertDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<ContentPageUpsertDto>>> AdminGet(Guid id)
    {
        var page = await _repo.GetByIdAsync(id);

        if (page == null)
            return NotFound(ApiResponse<object>.Fail("Content page not found", "NOT_FOUND"));

        var dto = _mapper.Map<ContentPageUpsertDto>(page);
        return Ok(ApiResponse<ContentPageUpsertDto>.Ok(dto));
    }

    // =========================
    // Public: get page + blocks by city + slug
    // GET: api/contentpages/city/{cityId}/{slug}
    // =========================
    [HttpGet("city/{cityId:guid}/{slug}")]
    [ProducesResponseType(typeof(ApiResponse<ContentPageWithBlocksDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<ContentPageWithBlocksDto>>> GetByCitySlugWithBlocks(Guid cityId, string slug)
    {
        var page = await _repo.GetByCitySlugAsync(cityId, slug, onlyPublished: true);

        if (page == null)
            return NotFound(ApiResponse<object>.Fail("Content page not found", "NOT_FOUND"));

        var blocks = await _blockRepo.GetByPageAsync(page.Id, onlyEnabled: true);

        var dto = _mapper.Map<ContentPageWithBlocksDto>(page);
        dto.Blocks = _mapper.Map<List<ContentBlockDto>>(blocks.OrderBy(x => x.SortOrder));

        return Ok(ApiResponse<ContentPageWithBlocksDto>.Ok(dto));
    }

    // =========================
    // Admin: get page + blocks
    // GET: api/contentpages/admin/{pageId}/with-blocks
    // =========================
    [Authorize(Roles = "Admin")]
    [HttpGet("admin/{pageId:guid}/with-blocks")]
    [ProducesResponseType(typeof(ApiResponse<ContentPageWithBlocksDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<ContentPageWithBlocksDto>>> AdminGetWithBlocks(Guid pageId)
    {
        var page = await _repo.GetByIdAsync(pageId);

        if (page == null)
            return NotFound(ApiResponse<object>.Fail("Content page not found", "NOT_FOUND"));

        var blocks = await _blockRepo.GetByPageAsync(page.Id, onlyEnabled: false);

        var dto = _mapper.Map<ContentPageWithBlocksDto>(page);
        dto.Blocks = _mapper.Map<List<ContentBlockDto>>(blocks.OrderBy(x => x.SortOrder));

        return Ok(ApiResponse<ContentPageWithBlocksDto>.Ok(dto));
    }

    // =========================
    // Admin: create page
    // POST: api/contentpages/admin
    // =========================
    [HttpPost("admin")]
    [ProducesResponseType(typeof(ApiResponse<ContentPageUpsertDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<ContentPageUpsertDto>>> AdminCreate([FromBody] ContentPageUpsertDto dto)
    {
        var model = _mapper.Map<ContentPage>(dto);

        var created = await _repo.AddAsync(model);

        var createdDto = _mapper.Map<ContentPageUpsertDto>(created);

        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<ContentPageUpsertDto>.Ok(createdDto, "Content page created successfully"));
    }

    // =========================
    // Admin: update page
    // PUT: api/contentpages/admin/{id}
    // =========================
    [HttpPut("admin/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ContentPageUpsertDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<ContentPageUpsertDto>>> AdminUpdate(Guid id, [FromBody] ContentPageUpsertDto dto)
    {
        var model = await _repo.GetByIdAsync(id);

        if (model == null)
            return NotFound(ApiResponse<object>.Fail("Content page not found", "NOT_FOUND"));

        dto.Id = id;
        _mapper.Map(dto, model);

        await _repo.UpdateAsync(model);

        var updatedDto = _mapper.Map<ContentPageUpsertDto>(model);
        return Ok(ApiResponse<ContentPageUpsertDto>.Ok(updatedDto, "Content page updated successfully"));
    }

    // =========================
    // Admin: delete page (soft delete)
    // DELETE: api/contentpages/admin/{id}
    // =========================
    [HttpDelete("admin/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<object>>> AdminDelete(Guid id)
    {
        var deleted = await _repo.SoftDeleteAsync(id);

        if (!deleted)
            return NotFound(ApiResponse<object>.Fail("Content page not found", "NOT_FOUND"));

        return Ok(ApiResponse<object>.Ok(null, "Content page deleted successfully"));
    }
}
