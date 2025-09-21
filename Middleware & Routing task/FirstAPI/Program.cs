using Microsoft.EntityFrameworkCore;
using FirstAPI.Models;

namespace FirstAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("cs")));
            builder.Services.AddScoped<FirstAPI.Repositories.IEmployeeRepository, FirstAPI.Repositories.EmployeeRepository>();
            builder.Services.AddTransient<FirstAPI.Middlewares.RequestTimingMiddleware>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<FirstAPI.Middlewares.SimpleLoggingMiddleware>();
            app.UseMiddleware<FirstAPI.Middlewares.RequestTimingMiddleware>();

            app.UseHttpsRedirection(); 
            app.UseAuthorization();

            app.MapGet("/hello", () => Results.Ok(new { message = "Hello from FirstAPI!" }));

            app.MapGet("/employees/count", async (FirstAPI.Repositories.IEmployeeRepository repo) =>
            {
                var list = await repo.GetAllAsync();
                return Results.Ok(new { count = list?.Count() ?? 0 });
            });

            app.MapControllers();

            app.Run();
        }
    }
}
