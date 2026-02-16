using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RamziBazaz.Core.Entities;
using RamziBazaz.Web.Data;

namespace RamziBazaz.Web.Services;

public class SavedItemsService
{
    private readonly WebIdentityDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public SavedItemsService(WebIdentityDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<string?> GetUserIdAsync(System.Security.Claims.ClaimsPrincipal user)
    {
        var u = await _userManager.GetUserAsync(user);
        return u?.Id;
    }

    public async Task<bool> IsSavedAsync(string userId, string itemType, Guid itemId)
        => await _db.UserSavedItems.AnyAsync(x =>
            !x.IsDeleted && x.UserId == userId && x.ItemType == itemType && x.ItemId == itemId);

    public async Task SaveAsync(string userId, string itemType, Guid itemId)
    {
        // avoid duplicates by unique index
        if (await IsSavedAsync(userId, itemType, itemId)) return;

        _db.UserSavedItems.Add(new UserSavedItem
        {
            UserId = userId,
            ItemType = itemType,
            ItemId = itemId,
            SavedAtUtc = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
    }

    public async Task UnsaveAsync(string userId, string itemType, Guid itemId)
    {
        var row = await _db.UserSavedItems.FirstOrDefaultAsync(x =>
            !x.IsDeleted && x.UserId == userId && x.ItemType == itemType && x.ItemId == itemId);

        if (row == null) return;

        // soft delete
        row.IsDeleted = true;
        await _db.SaveChangesAsync();
    }

    public async Task<List<UserSavedItem>> ListAsync(string userId)
    {
        return await _db.UserSavedItems
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.UserId == userId)
            .OrderByDescending(x => x.SavedAtUtc)
            .ToListAsync();
    }
}
