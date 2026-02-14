using Microsoft.EntityFrameworkCore;
using RamziBazaz.Core.Entities;

namespace RamziBazaz.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<City> Cities => Set<City>();
        public DbSet<Market> Markets => Set<Market>();
        public DbSet<Hotel> Hotels => Set<Hotel>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<EntityImage> EntityImages => Set<EntityImage>();
        public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
        public DbSet<ContentPage> ContentPages => Set<ContentPage>();
        public DbSet<ContentBlock> ContentBlocks => Set<ContentBlock>();
    }

}
