using Microsoft.EntityFrameworkCore;
using TestBackend.Database;
using TestBackend.Extensions;
using TestBackend.Features.CarBrands;
using TestBackend.Features.CarBrands.UseCase;
using TestBackend.Migrations.Seeders;

namespace TestBackend
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();            

            builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Database")).UseSnakeCaseNamingConvention());

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddScoped<GetCarBrands>();
            builder.Services.AddScoped<CreateCarBrand>();
            builder.Services.AddScoped<UpdateCarBrand>();
            builder.Services.AddScoped<DeleteCarBrand>();

            var app = builder.Build();

            app.UseCors("AllowAll");
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                app.UseSwaggerUI();

                //app.UseSwaggerUI(options =>
                //{
                //    options.SwaggerEndpoint("/openapi/v1.json", "TestBackend v1");
                //});


                app.ApplyMigrations();
            }

            app.CarBrandSeederDbContext<AppDbContext>(db => CarBrandSeeder.Seed(db).Wait());

            CarBrandEndpoints.Map(app);

            app.UseHttpsRedirection();
            app.UseAuthorization();

            app.Run();
        }
    }
}
