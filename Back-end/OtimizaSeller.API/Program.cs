
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OtimizaSeller.API.Application.Services;
using OtimizaSeller.API.Application.Services.Interface;
using OtimizaSeller.API.Infrastructure.Context;
using OtimizaSeller.API.Infrastructure.Repositories;
using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;
using OtimizaSeller.API.Middlewares;
using System.Text;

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

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new()
                {
                    ValidateIssuerSigningKey = true,
                    //ValidateIssuer = true,
                    //ValidateAudience = true,
                    ValidateLifetime = true,

                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config.GetSection("JwtSettings:Token").ToString()!));

                    //ValidAudience = jwtSettings.Audience,
                    //ValidIssuer = jwtSettings.Issuer,
                };
            });

            // Add context
            builder.Services.AddDbContext<OtimizaSellerDbContext>(options 
                => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Add repository scopeds
            builder.Services.AddScoped<IEstoqueRepository, EstoqueRepository>();
            builder.Services.AddScoped<IHistoricoVendasRepository, HistoricoVendasRepository>();

            // Add service scopeds 
            //builder.Services.AddScoped<IEstoqueService, EstoqueService>();
            builder.Services.AddScoped<IHistoricoVendasService, HistoricoVendasService>();
            builder.Services.AddScoped<IEstoqueService, EstoqueService>();

            builder.Services.AddCors(options => options.AddPolicy("OtimizaSeller", policy =>
            {
                policy.WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod();
            }));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseMiddleware<OtimizaSellerMIddleware>();

            app.UseCors("OtimizaSeller");

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
