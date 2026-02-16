using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RamziBazaz.Web.Data;
using System.ComponentModel.DataAnnotations;

namespace RamziBazaz.Web.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public RegisterModel(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<IdentityRole> roleManager  )
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Required, StringLength(120)]
        public string FullName { get; set; } = "";

        [Required, StringLength(2)]
        public string CountryCode { get; set; } = "IQ";

        [StringLength(30)]
        public string? WhatsApp { get; set; }

        [StringLength(80)]
        public string? BusinessType { get; set; }

        [StringLength(200)]
        public string? ProductInterest { get; set; }
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var user = new ApplicationUser
        {
            UserName = Input.Email,
            Email = Input.Email,
            FullName = Input.FullName,
            CountryCode = Input.CountryCode,
            WhatsApp = Input.WhatsApp,
            BusinessType = Input.BusinessType,
            ProductInterest = Input.ProductInterest
        };

        // Ensure roles exist
        if (!await _roleManager.RoleExistsAsync("User"))
            await _roleManager.CreateAsync(new IdentityRole("User"));

        if (!await _roleManager.RoleExistsAsync("Admin"))
            await _roleManager.CreateAsync(new IdentityRole("Admin"));

        var result = await _userManager.CreateAsync(user, Input.Password);

        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "Admin");

            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToPage("/Account/Dashboard");
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);

        return Page();
    }
}














//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;
//using System.ComponentModel.DataAnnotations;

//namespace RamziBazaz.Web.Pages.Account;

//public class RegisterModel : PageModel
//{
//    private readonly UserManager<IdentityUser> _userManager;
//    private readonly SignInManager<IdentityUser> _signInManager;

//    public RegisterModel(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
//    {
//        _userManager = userManager;
//        _signInManager = signInManager;
//    }

//    [BindProperty]
//    public InputModel Input { get; set; } = new();

//    public class InputModel
//    {
//        [Required, EmailAddress]
//        public string Email { get; set; } = "";

//        [Required, MinLength(6)]
//        [DataType(DataType.Password)]
//        public string Password { get; set; } = "";

//        [Required]
//        [DataType(DataType.Password)]
//        [Compare(nameof(Password))]
//        public string ConfirmPassword { get; set; } = "";
//    }

//    public void OnGet() { }

//    public async Task<IActionResult> OnPostAsync()
//    {
//        if (!ModelState.IsValid) return Page();

//        var user = new IdentityUser
//        {
//            UserName = Input.Email.Trim().ToLower(),
//            Email = Input.Email.Trim().ToLower()
//        };

//        var result = await _userManager.CreateAsync(user, Input.Password);

//        if (!result.Succeeded)
//        {
//            foreach (var err in result.Errors)
//                ModelState.AddModelError("", err.Description);
//            return Page();
//        }

//        await _signInManager.SignInAsync(user, isPersistent: false);
//        return RedirectToPage("/Index");
//    }
//}
