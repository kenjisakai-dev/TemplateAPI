using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TemplateAPI.Services;
using TemplateContext.Context;
using TemplateDomain.Interface;

namespace TemplateAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string não configurada.");

            // Add services to the container.
            builder.Services.AddDbContext<TemplateDbContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddScoped<IProdutoService, ProdutoService>();

            builder.Services.AddControllers();
            builder.Services.AddProblemDetails();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            app.UseExceptionHandler();
            app.UseStatusCodePages();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
