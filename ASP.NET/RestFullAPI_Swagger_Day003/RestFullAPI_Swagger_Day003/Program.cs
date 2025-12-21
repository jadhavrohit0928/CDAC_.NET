
using Microsoft.EntityFrameworkCore;
using RestFullAPI_Swagger_Day003.Model;
using Microsoft.Extensions.DependencyInjection;
using RestFullAPI_Swagger_Day003.Data;

namespace RestFullAPI_Swagger_Day003
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<RestFullAPI_Swagger_Day003Context>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("RestFullAPI_Swagger_Day003Context") ?? throw new InvalidOperationException("Connection string 'RestFullAPI_Swagger_Day003Context' not found.")));

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            // 2. Register the DbContext

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));


            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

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
