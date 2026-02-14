using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Enums;
using RamziBazaz.Infrastructure.Data;

namespace RamziBazaz.Api.Controllers;

[Route("api/images")]
[ApiController]
public class EntityImagesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;
    private readonly IMapper _mapper;

    public EntityImagesController(AppDbContext db, IWebHostEnvironment env, IMapper mapper)
    {
        _db = db;
        _env = env;
        _mapper = mapper;
    }

    // =========================
    // LIST images by entity
    // GET: api/images/{entityType}/{entityId}
    // =========================
    [HttpGet("{entityType}/{entityId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<EntityImageDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<EntityImageDto>>>> Get(
        ReviewEntityType entityType,
        Guid entityId)
    {
        try
        {
            var list = await _db.EntityImages
               .Where(x => !x.IsDeleted && x.EntityType == entityType && x.EntityId == entityId)
               .OrderByDescending(x => x.IsCover)
               .ThenBy(x => x.SortOrder)
               .ToListAsync();

            var dtoList = _mapper.Map<List<EntityImageDto>>(list);

            return Ok(ApiResponse<IReadOnlyList<EntityImageDto>>.Ok(dtoList));
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    // =========================
    // UPLOAD multiple files
    // POST: api/images/{entityType}/{entityId}
    // =========================
    [HttpPost("{entityType}/{entityId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<EntityImageDto>>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<EntityImageDto>>>> Upload(
        ReviewEntityType entityType,
        Guid entityId,
        [FromForm] List<IFormFile> files)
    {
        if (files == null || files.Count == 0)
            return BadRequest(ApiResponse<object>.Fail("No files uploaded", "NO_FILES"));

        var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

        var folderName = entityType == ReviewEntityType.Hotel ? "hotels" : "markets";
        var folder = Path.Combine(webRoot, "uploads", folderName);

        Directory.CreateDirectory(folder);

        // current max sort order
        var maxSort = await _db.EntityImages
            .Where(x => !x.IsDeleted && x.EntityType == entityType && x.EntityId == entityId)
            .Select(x => (int?)x.SortOrder)
            .MaxAsync() ?? 0;

        var anyExisting = await _db.EntityImages.AnyAsync(x =>
            !x.IsDeleted && x.EntityType == entityType && x.EntityId == entityId);

        var created = new List<EntityImage>();

        foreach (var file in files)
        {
            if (file == null || file.Length == 0) continue;

            // optional: validate type
            // if (!file.ContentType.StartsWith("image/")) continue;

            if (file.Length > 5_000_000) continue; // 5MB limit

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(folder, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            maxSort++;

            created.Add(new EntityImage
            {
                EntityType = entityType,
                EntityId = entityId,
                ImageUrl = $"/uploads/{folderName}/{fileName}",
                SortOrder = maxSort,
                IsCover = !anyExisting && created.Count == 0 // first ever image => cover
            });
        }

        if (created.Count == 0)
            return BadRequest(ApiResponse<object>.Fail("No valid images uploaded.", "NO_VALID_IMAGES"));

        _db.EntityImages.AddRange(created);
        await _db.SaveChangesAsync();

        var result = _mapper.Map<List<EntityImageDto>>(created);

        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<IReadOnlyList<EntityImageDto>>.Ok(result, "Images uploaded successfully"));
    }

    // =========================
    // SET cover image
    // PUT: api/images/{entityType}/{entityId}/cover/{imageId}
    // =========================
    [HttpPut("{entityType}/{entityId:guid}/cover/{imageId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<object>>> SetCover(
        ReviewEntityType entityType,
        Guid entityId,
        Guid imageId)
    {
        var images = await _db.EntityImages
            .Where(x => !x.IsDeleted && x.EntityType == entityType && x.EntityId == entityId)
            .ToListAsync();

        if (images.Count == 0)
            return NotFound(ApiResponse<object>.Fail("No images found", "NOT_FOUND"));

        foreach (var img in images)
            img.IsCover = (img.Id == imageId);

        await _db.SaveChangesAsync();

        return Ok(ApiResponse<object>.Ok(null, "Cover image updated"));
    }

    // =========================
    // REORDER images
    // PUT: api/images/{entityType}/{entityId}/reorder
    // =========================
    [HttpPut("{entityType}/{entityId:guid}/reorder")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<object>>> Reorder(
        ReviewEntityType entityType,
        Guid entityId,
        [FromBody] ReorderImagesDto dto)
    {
        var images = await _db.EntityImages
            .Where(x => !x.IsDeleted && x.EntityType == entityType && x.EntityId == entityId)
            .ToListAsync();

        var map = images.ToDictionary(x => x.Id, x => x);

        for (int i = 0; i < dto.OrderedImageIds.Count; i++)
        {
            if (map.TryGetValue(dto.OrderedImageIds[i], out var img))
                img.SortOrder = i + 1;
        }

        await _db.SaveChangesAsync();

        return Ok(ApiResponse<object>.Ok(null, "Images reordered"));
    }

    // =========================
    // DELETE image (soft delete + delete physical file)
    // DELETE: api/images/{imageId}
    // =========================
    [HttpDelete("{imageId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid imageId)
    {
        var img = await _db.EntityImages.FirstOrDefaultAsync(x => x.Id == imageId && !x.IsDeleted);

        if (img == null)
            return NotFound(ApiResponse<object>.Fail("Image not found", "NOT_FOUND"));

        img.IsDeleted = true;

        // delete file physically
        var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var physical = Path.Combine(webRoot, img.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

        if (System.IO.File.Exists(physical))
            System.IO.File.Delete(physical);

        await _db.SaveChangesAsync();

        return Ok(ApiResponse<object>.Ok(null, "Image deleted"));
    }
}
