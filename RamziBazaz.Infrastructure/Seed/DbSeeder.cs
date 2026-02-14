using RamziBazaz.Core.Entities;
using RamziBazaz.Infrastructure.Data;

namespace RamziBazaz.Infrastructure.Seed
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Cities.Any()) return;

            var guangzhou = new City
            {
                Slug = "guangzhou",
                NameAr = "قوانغتشو",
                NameEn = "Guangzhou",
                NameKu = "گوانگژۆو",
                Description = "Pilot city model"
            };

            db.Cities.Add(guangzhou);
            db.SaveChanges();
        }
    }
}
