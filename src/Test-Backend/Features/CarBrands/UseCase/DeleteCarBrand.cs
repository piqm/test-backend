using Microsoft.EntityFrameworkCore;
using Npgsql;
using TestBackend.Database;
using TestBackend.Features.CarBrands.Infrastructure;

namespace TestBackend.Features.CarBrands.UseCase
{
    internal sealed class DeleteCarBrand(AppDbContext context)
    {
        public async Task<CarBrand> Handle(Guid id)
        {
            CarBrand? carBrand = await context.CarBrands.GetById(id);

            if (carBrand is null)
            {
                throw new Exception("The cardBand was not found");
            }

            context.CarBrands.Remove(carBrand);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException e)
                when (e.InnerException is NpgsqlException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                throw new Exception("The carBrand not deleted", e);
            }

            return carBrand;
        }
    }
}
