using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace RamziBazaz.Web.Data;

public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(120)]
    public string FullName { get; set; } = "";

    [Required]
    [StringLength(2)]
    public string CountryCode { get; set; } = "IQ"; // ISO2: IQ, AE, ...

    // Optional
    [StringLength(30)]
    public string? WhatsApp { get; set; }

    [StringLength(80)]
    public string? BusinessType { get; set; }

    [StringLength(200)]
    public string? ProductInterest { get; set; }
}
