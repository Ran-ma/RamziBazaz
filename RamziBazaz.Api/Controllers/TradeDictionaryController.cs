using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RamziBazaz.Core.DTOs;
using RamziBazaz.Infrastructure.Data;

namespace RamziBazaz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TradeDictionaryController : ControllerBase
{
    private readonly AppDbContext _db;
    public TradeDictionaryController(AppDbContext db) => _db = db;

    // GET api/tradedictionary/categories
    [HttpGet("categories")]
    public async Task<IActionResult> Categories()
    {
        var cats = await _db.TradeDictionaryCategories
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.IsActive)
            .OrderBy(x => x.SortOrder)
            .Select(x => new TradeCategoryDto
            {
                Id = x.Id,
                NameEn = x.NameEn,
                NameAr = x.NameAr,
                NameZh = x.NameZh,
                NameKu = x.NameKu,
                SortOrder = x.SortOrder
            })
            .ToListAsync();

        return Ok(cats);
    }

    // GET api/tradedictionary/search?categoryId=...&q=...&page=1&pageSize=20
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] Guid? categoryId, [FromQuery] string? q, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 5, 100);
        q = (q ?? "").Trim();

        var query = _db.TradeDictionaryTerms
            .AsNoTracking()
            .Include(x => x.Category)
            .Where(x => !x.IsDeleted && x.IsActive && x.Category != null && x.Category.IsActive);

        if (categoryId != null)
            query = query.Where(x => x.CategoryId == categoryId);

        if (!string.IsNullOrWhiteSpace(q))
        {
            // search across EN/AR/ZH (and KU)
            query = query.Where(x =>
                x.TermEn.Contains(q) || x.TermAr.Contains(q) || x.TermZh.Contains(q) ||
                (x.TermKu != null && x.TermKu.Contains(q)) ||
                x.DefinitionEn.Contains(q) || x.DefinitionAr.Contains(q) || x.DefinitionZh.Contains(q) ||
                (x.DefinitionKu != null && x.DefinitionKu.Contains(q))
            );
        }

        var total = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.TermEn)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new TradeTermDto
            {
                Id = x.Id,
                CategoryId = x.CategoryId,
                CategoryNameEn = x.Category!.NameEn,
                CategoryNameAr = x.Category!.NameAr,
                CategoryNameZh = x.Category!.NameZh,
                CategoryNameKu = x.Category!.NameKu,

                TermEn = x.TermEn,
                TermAr = x.TermAr,
                TermZh = x.TermZh,
                TermKu = x.TermKu,

                DefinitionEn = x.DefinitionEn,
                DefinitionAr = x.DefinitionAr,
                DefinitionZh = x.DefinitionZh,
                DefinitionKu = x.DefinitionKu,

                AudioEnUrl = x.AudioEnUrl,
                AudioArUrl = x.AudioArUrl,
                AudioZhUrl = x.AudioZhUrl,
                AudioKuUrl = x.AudioKuUrl
            })
            .ToListAsync();

        return Ok(new PagedResultDto<TradeTermDto>
        {
            Page = page,
            PageSize = pageSize,
            Total = total,
            Items = items
        });
    }
}
