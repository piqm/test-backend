
using Microsoft.EntityFrameworkCore;
using TestBackend.Database;
using TestBackend.Shared.Results;

namespace TestBackend.Features.CarBrands.UseCase
{
    public sealed class GetCarBrands(AppDbContext context)
    {
        public sealed record CarBrandResponse(
           Guid Id,
           string Name,
           string Description           
       );

        public sealed record PaginatedCarBrandResponse(
            IEnumerable<CarBrandResponse> CarBrands,
            int TotalCount,
            int PageNumber,
            int PageSize,
            int TotalPages,
            bool HasPreviousPage,
            bool HasNextPage
        );

        public async Task<Result<PaginatedCarBrandResponse>> Handle(
            Guid userId,
            int pageNumber = 1,
            int pageSize = 10
            )
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100; // Limitar tamaño máximo            

            var queryBase = context.CarBrands;
            
            // Obtener el conteo total antes de aplicar paginación
            var totalCount = await queryBase.CountAsync();

            // Aplicar paginación
            var carBrands = await queryBase
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new CarBrandResponse(
                    t.Id,
                    t.Name,
                    t.Description
                    
                ))
                .ToListAsync();

            // Calcular información de paginación
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            var hasPreviousPage = pageNumber > 1;
            var hasNextPage = pageNumber < totalPages;

            return new PaginatedCarBrandResponse(
                carBrands,
                totalCount,
                pageNumber,
                pageSize,
                totalPages,
                hasPreviousPage,
                hasNextPage
            );
        }
    }
}
