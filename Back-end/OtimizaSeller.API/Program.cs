
using OtimizaSeller.API.Application.Services;
using OtimizaSeller.API.Application.Services.Interface;
using OtimizaSeller.API.Infrastructure.Repositories;
using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;

namespace OtimizaSeller.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // Add repository scopeds
            builder.Services.AddScoped<IEstoqueRepository, EstoqueRepository>();
            builder.Services.AddScoped<IHistoricoVendasRepository, HistoricoVendasRepository>();

            // Add service scopeds 
            builder.Services.AddScoped<IEstoqueService, IEstoqueService>();
            builder.Services.AddScoped<IHistoricoVendasService, HistoricoVendasService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
