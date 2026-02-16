using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RamziBazaz.Core.Entities;

namespace RamziBazaz.Web.Data;

public class WebIdentityDbContext : IdentityDbContext<ApplicationUser>
{
    public WebIdentityDbContext(DbContextOptions<WebIdentityDbContext> options)
        : base(options) { }
    public DbSet<UserSavedItem> UserSavedItems => Set<UserSavedItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // optional: index for faster filtering by country later
        builder.Entity<ApplicationUser>()
            .HasIndex(x => x.CountryCode);
    }
}
