using Microsoft.EntityFrameworkCore;

namespace TestBackend.Features.CarBrands.Infrastructure
{
    internal static class CarBrandDbSetExtensions
    {
        public static async Task<CarBrand?> GetById(this DbSet<CarBrand> tasks, Guid id)
        {
            return await tasks.SingleOrDefaultAsync(u => u.Id == id);
        }
    }
}
