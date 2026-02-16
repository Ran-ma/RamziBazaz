using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Web.Services;
using RamziBazaz.Core.Entities;

namespace RamziBazaz.Web.Pages.Account;

[Authorize]
public class SavedItemsModel : PageModel
{
    private readonly SavedItemsService _saved;

    public SavedItemsModel(SavedItemsService saved) => _saved = saved;

    public List<UserSavedItem> Items { get; set; } = [];

    public async Task OnGetAsync()
    {
        var userId = await _saved.GetUserIdAsync(User);
        if (!string.IsNullOrEmpty(userId))
            Items = await _saved.ListAsync(userId);
    }
}
