using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.Data;
using TestBackend.Database;
using TestBackend.Features;

namespace TestBackend.Migrations.Seeders
{
    public static class CarBrandSeeder
    {
        public static async Task Seed(AppDbContext db)
        {
            var brandsToSeed = new[]
            {
                new CarBrand
                {
                    Id = new Guid("8bca6b78-6eae-4e32-b850-f1ee5531ed83"),
                    Name = "Toyota",
                    Description = "Marca japonesa reconocida por su fiabilidad.",
                    CreatedOnUtc = DateTime.UtcNow
                },
                new CarBrand
                {
                    Id = new Guid("5a1f993f-d324-4cc7-b070-f29074c3b900"),
                    Name = "Ford",
                    Description = "Fabricante estadounidense con historia en autos y camionetas.",
                    CreatedOnUtc = DateTime.UtcNow
                },
                new CarBrand
                {
                    Id = new Guid("1bcd6f63-b85d-444f-81cc-a793d822845b"),
                    Name = "Honda",
                    Description = "Marca japonesa famosa por autos y motocicletas.",
                    CreatedOnUtc = DateTime.UtcNow
                },
                new CarBrand
                {
                    Id = new Guid("ec226602-2cc8-4318-b7c5-20966d11d694"),
                    Name = "Volkswagen",
                    Description = "Marca alemana conocida por el Golf y el Beetle.",
                    CreatedOnUtc = DateTime.UtcNow
                }
            };

            foreach (var brand in brandsToSeed)
            {
                bool exists = await db.CarBrands.AnyAsync(cb => cb.Name == brand.Name);
                if (!exists)
                {
                    await db.CarBrands.AddAsync(brand);
                }
            }

            await db.SaveChangesAsync();

        }
    }
}
