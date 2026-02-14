using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RamziBazaz.Web.Pages.Account;

[Authorize]
public class DashboardModel : PageModel
{
    public void OnGet() { }
}
