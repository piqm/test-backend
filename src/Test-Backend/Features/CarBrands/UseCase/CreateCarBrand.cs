using Microsoft.EntityFrameworkCore;
using Npgsql;
using TestBackend.Database;

namespace TestBackend.Features.CarBrands.UseCase
{
    public sealed class CreateCarBrand(AppDbContext context)
    {
        public sealed record Request(string Name, string Description);

        public async Task<CarBrand> Handle(Request request)
        {
            var carBrand = new CarBrand
            {
                Id = Guid.NewGuid(),
                Name= request.Name,
                Description = request.Description,                
                CreatedOnUtc = DateTime.UtcNow,
            };

            context.CarBrands.Add(carBrand);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException e)
                when (e.InnerException is NpgsqlException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                throw new Exception("Error creating taks", e);
            }

            return carBrand;
        }
    }
}
