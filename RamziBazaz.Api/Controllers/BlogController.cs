using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Interfaces;

namespace RamziBazaz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlogController : ControllerBase
{
    private readonly IBlogPostRepository _repo;
    private readonly IMapper _mapper;

    public BlogController(IBlogPostRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    // =========================
    // Admin: list all (published + draft)
    // GET: api/blog/admin
    // =========================
    [HttpGet("admin")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<BlogPostDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<BlogPostDto>>>> AdminList(
        [FromQuery] string? category,
        [FromQuery] string? q,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var posts = await _repo.SearchAsync(category, q, page, pageSize, onlyPublished: false);
        var dtoList = _mapper.Map<List<BlogPostDto>>(posts);

        return Ok(ApiResponse<IReadOnlyList<BlogPostDto>>.Ok(dtoList));
    }

    // =========================
    // Admin: get by id (for edit)
    // GET: api/blog/admin/{id}
    // =========================
    [HttpGet("admin/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<BlogPostDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<BlogPostDto>>> AdminGet(Guid id)
    {
        var post = await _repo.GetByIdAsync(id);

        if (post == null)
            return NotFound(ApiResponse<object>.Fail("Post not found", "NOT_FOUND"));

        var dto = _mapper.Map<BlogPostDto>(post);
        return Ok(ApiResponse<BlogPostDto>.Ok(dto));
    }

    // =========================
    // Public: latest (homepage)
    // GET: api/blog/latest?take=4
    // =========================
    [HttpGet("latest")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<BlogPostDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<BlogPostDto>>>> Latest([FromQuery] int take = 4)
    {
        var posts = await _repo.GetLatestAsync(take, onlyPublished: true);
        var dtoList = _mapper.Map<List<BlogPostDto>>(posts);

        return Ok(ApiResponse<IReadOnlyList<BlogPostDto>>.Ok(dtoList));
    }

    // =========================
    // Public: list
    // GET: api/blog?category=&q=&page=1&pageSize=12
    // =========================
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<BlogPostDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<BlogPostDto>>>> List(
        [FromQuery] string? category,
        [FromQuery] string? q,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        var posts = await _repo.SearchAsync(category, q, page, pageSize, onlyPublished: true);
        var dtoList = _mapper.Map<List<BlogPostDto>>(posts);

        return Ok(ApiResponse<IReadOnlyList<BlogPostDto>>.Ok(dtoList));
    }

    // =========================
    // Public: details by slug
    // GET: api/blog/{slug}
    // =========================
    [HttpGet("{slug}")]
    [ProducesResponseType(typeof(ApiResponse<BlogPostDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<BlogPostDto>>> Details(string slug)
    {
        var post = await _repo.GetBySlugAsync(slug);

        if (post == null || !post.IsPublished)
            return NotFound(ApiResponse<object>.Fail("Post not found", "NOT_FOUND"));

        var dto = _mapper.Map<BlogPostDto>(post);
        return Ok(ApiResponse<BlogPostDto>.Ok(dto));
    }

    // =========================
    // Admin: create
    // POST: api/blog
    // =========================
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<BlogPostDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<BlogPostDto>>> Create([FromBody] BlogPostDto dto)
    {
        var model = _mapper.Map<BlogPost>(dto);

        model.PublishedAt = Helpers.LangHelper.ToUtc(dto.PublishedAt);

        if (model.IsPublished && model.PublishedAt == null)
            model.PublishedAt = DateTime.UtcNow;

        var created = await _repo.AddAsync(model);

        var createdDto = _mapper.Map<BlogPostDto>(created);

        // CreatedAtAction uses Details(slug)
        return CreatedAtAction(
            nameof(Details),
            new { slug = created.Slug },
            ApiResponse<BlogPostDto>.Ok(createdDto, "Post created successfully")
        );
    }

    // =========================
    // Admin: update by id
    // PUT: api/blog/{id}
    // =========================
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<BlogPostDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<BlogPostDto>>> Update(Guid id, [FromBody] BlogPostDto dto)
    {
        var model = await _repo.GetByIdAsync(id);

        if (model == null)
            return NotFound(ApiResponse<object>.Fail("Post not found", "NOT_FOUND"));

        dto.Id = id;
        _mapper.Map(dto, model);

        model.PublishedAt = Helpers.LangHelper.ToUtc(dto.PublishedAt);

        if (model.IsPublished && model.PublishedAt == null)
            model.PublishedAt = DateTime.UtcNow;

        model.UpdatedAt = DateTime.UtcNow;

        await _repo.UpdateAsync(model);

        var updatedDto = _mapper.Map<BlogPostDto>(model);
        return Ok(ApiResponse<BlogPostDto>.Ok(updatedDto, "Post updated successfully"));
    }

    // =========================
    // Admin: soft delete
    // DELETE: api/blog/{id}
    // =========================
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
    {
        // With the updated repo signature: SoftDeleteAsync(id) returns bool
        var deleted = await _repo.SoftDeleteAsync(id);

        if (!deleted)
            return NotFound(ApiResponse<object>.Fail("Post not found", "NOT_FOUND"));

        return Ok(ApiResponse<object>.Ok(null, "Post deleted successfully"));
    }
}
