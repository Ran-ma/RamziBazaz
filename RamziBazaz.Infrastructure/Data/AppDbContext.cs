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
        public DbSet<CustomsDutyRule> CustomsDutyRules => Set<CustomsDutyRule>();
        public DbSet<TradeDictionaryCategory> TradeDictionaryCategories => Set<TradeDictionaryCategory>();
        public DbSet<TradeDictionaryTerm> TradeDictionaryTerms => Set<TradeDictionaryTerm>();
        public DbSet<UserSavedItem> UserSavedItems => Set<UserSavedItem>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =============================
            // Trade Dictionary relationships
            // =============================
            modelBuilder.Entity<TradeDictionaryTerm>()
                .HasOne(x => x.Category)
                .WithMany()
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // =============================
            // Optional: Indexes for search performance
            // =============================
            modelBuilder.Entity<TradeDictionaryTerm>()
                .HasIndex(x => x.TermEn);

            modelBuilder.Entity<TradeDictionaryTerm>()
                .HasIndex(x => x.TermAr);

            modelBuilder.Entity<TradeDictionaryTerm>()
                .HasIndex(x => x.TermZh);

            modelBuilder.Entity<UserSavedItem>()
    .HasIndex(x => new { x.UserId, x.ItemType, x.ItemId })
    .IsUnique();

        }

    }

}
