using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Web.Data;
using Microsoft.AspNetCore.Authorization;

namespace RamziBazaz.Web.Pages.Account;

[Authorize]
public class DashboardModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardModel(UserManager<ApplicationUser> userManager)
        => _userManager = userManager;

    public ApplicationUser? CurrentUser { get; set; }

    public async Task OnGetAsync()
    {
        CurrentUser = await _userManager.GetUserAsync(User);
    }
}





//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc.RazorPages;

//namespace RamziBazaz.Web.Pages.Account;

//[Authorize]
//public class DashboardModel : PageModel
//{
//    public void OnGet() { }
//}
