using Microsoft.EntityFrameworkCore;
using TestBackend.Database;
using TestBackend.Features;

namespace UnitTestCarBrand
{
    public class CarBrandEndpointTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            var context = new AppDbContext(options);

            // Seed data
            context.CarBrands.AddRange(
                new CarBrand { Id = Guid.NewGuid(), Name = "Toyota" },
                new CarBrand { Id = Guid.NewGuid(), Name = "Ford" },
                new CarBrand { Id = Guid.NewGuid(), Name = "Honda" }
            );
            context.SaveChanges();
            return context;
        }

        [Fact]
        public async Task GetCarBrands_ReturnsAllBrands()
        {
            var context = GetInMemoryDbContext();

            var brands = await context.CarBrands.ToListAsync();

            Assert.Equal(3, brands.Count);
            Assert.Contains(brands, b => b.Name == "Toyota");
            Assert.Contains(brands, b => b.Name == "Ford");
            Assert.Contains(brands, b => b.Name == "Honda");
        }

        [Fact]
        public async Task CreateCarBrand_AddsBrand()
        {
            var context = GetInMemoryDbContext();
            var newBrand = new CarBrand { Id = Guid.NewGuid(), Name = "Mazda" };

            await context.CarBrands.AddAsync(newBrand);
            await context.SaveChangesAsync();

            var brands = await context.CarBrands.ToListAsync();
            Assert.Contains(brands, b => b.Name == "Mazda");
        }

        [Fact]
        public async Task UpdateCarBrand_ChangesBrandName()
        {
            var context = GetInMemoryDbContext();
            var brand = context.CarBrands.First();
            var originalName = brand.Name;
            brand.Name = "Renault";

            context.CarBrands.Update(brand);
            await context.SaveChangesAsync();

            var updatedBrand = await context.CarBrands.FindAsync(brand.Id);
            Assert.Equal("Renault", updatedBrand.Name);
            Assert.NotEqual(originalName, updatedBrand.Name);
        }

        [Fact]
        public async Task DeleteCarBrand_RemovesBrand()
        {
            var context = GetInMemoryDbContext();
            var brand = context.CarBrands.First();

            context.CarBrands.Remove(brand);
            await context.SaveChangesAsync();

            var brands = await context.CarBrands.ToListAsync();
            Assert.DoesNotContain(brands, b => b.Id == brand.Id);
        }
    }
}
