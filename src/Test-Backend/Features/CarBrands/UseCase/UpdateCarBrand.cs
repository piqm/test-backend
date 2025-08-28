using Microsoft.EntityFrameworkCore;
using Npgsql;
using TestBackend.Database;
using TestBackend.Features.CarBrands.Infrastructure;

namespace TestBackend.Features.CarBrands.UseCase
{
    public sealed class UpdateCarBrand(AppDbContext context)
    {
        public sealed record Request(
                   Guid Id,
                   string Name,
                   string Description
                   );

        public async Task<CarBrand> Handle(Request request)
        {

            CarBrand? carBrand = await context.CarBrands.GetById(request.Id);

            if (carBrand is null)
            {
                throw new Exception("The taks was not found");
            }

            carBrand.Name = request.Name;
            carBrand.Description = request.Description;
            carBrand.ModifiedOnUtc = DateTime.UtcNow;
            context.CarBrands.Update(carBrand);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException e)
                when (e.InnerException is NpgsqlException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                throw new Exception("Error creating task", e);
            }

            return carBrand;
        }

    }
}
