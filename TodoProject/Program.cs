
using Microsoft.EntityFrameworkCore;
using TodoProject.Domain;
using TodoProject.Repositories.Repositories.Concrete;
using TodoProject.Repositories.Repositories.Contracts;
using TodoProject.Services.Concrete;
using TodoProject.Services.Contracts;

namespace TodoProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddDbContext<TodoDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DatabaseConnection"));
            });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Injecting Dependicies
            builder.Services.AddTransient<ITodoService, TodoService>();
            builder.Services.AddTransient<ITodoRepository, TodoRepository>();
            builder.Services.AddTransient<IUserRepository, UserRepository>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
