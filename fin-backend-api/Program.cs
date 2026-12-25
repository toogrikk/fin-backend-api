using fin_backend_api.Data;
using fin_backend_api.Services;
using Microsoft.EntityFrameworkCore;
using fin_backend_api.DTOs;
using fin_backend_api.Models;
using fin_backend_api.Services;


namespace fin_backend_api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddAuthorization();
            builder.Services.AddOpenApi();

            // Подключени к постреейдж БД
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<UserService>();
            builder.Services.AddScoped<AccountService>();
            builder.Services.AddScoped<CategoryService>();
            builder.Services.AddScoped<TransactionService>();

            var app = builder.Build();


            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();

            // main
            //

            app.MapPost("/users", (RegistrationUserDTO dto, UserService userService) =>
            {
                var user = new User(dto.FirstName, dto.SecondName, dto.Email, false);
                userService.Create(user);
                return Results.Ok(user);
            });

            app.MapGet("/users/{id}", (int id, UserService userService) =>
            {
                var user = userService.GetById(id);

                if (user is null)
                    return Results.NotFound($"User with id {id} not found.");

                return Results.Ok(user);
            });

            app.Run();
        }
    }
}
