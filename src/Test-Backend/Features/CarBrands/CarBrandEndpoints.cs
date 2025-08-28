using Microsoft.AspNetCore.Mvc;
using TestBackend.Features.CarBrands.UseCase;

namespace TestBackend.Features.CarBrands
{
    internal static class CarBrandEndpoints
    {
        private const string Tag = "CarBrand";
        public static IEndpointRouteBuilder Map(IEndpointRouteBuilder builder)
        {
            builder.MapGet("carBrands/{id:guid}", async (
                Guid id,
                GetCarBrands useCase,
                [FromQuery] int pageNumber = 1,
                [FromQuery] int pageSize = 10) =>
            {
                var result = await useCase.Handle(id, pageNumber, pageSize);
                if (result.IsFailure)
                {
                    return Results.BadRequest(result.Errors);
                }
                return Results.Ok(result.Value);
            })
            .WithTags(Tag)
            .WithOpenApi();
            //.RequireAuthorization();

            builder.MapPost("carBrands", async (CreateCarBrand.Request request, CreateCarBrand useCase) =>
                await useCase.Handle(request))
                .WithTags(Tag)
                .WithOpenApi();
            //.RequireAuthorization();

            builder.MapPatch("carBrands", async (UpdateCarBrand.Request request, UpdateCarBrand useCase) =>
                await useCase.Handle(request))
                .WithTags(Tag)
                .WithOpenApi();
            //.RequireAuthorization();

            builder.MapDelete("carBrands/{id:guid}", async (Guid id, DeleteCarBrand useCase) =>
              await useCase.Handle(id))
              .WithTags(Tag)
              .WithOpenApi();
            //.RequireAuthorization();

            return builder;
        }
    }
}
