
using AulaMongo.Repositories;
using AulaMongo.Services;
using Minio;
using MongoDB.Driver;

namespace AulaMongo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddRouting(options => options.LowercaseUrls = true);

            builder.Services.AddSwaggerGen();

            // Add services to the container.

            // Register MongoDB client as a singleton service
            builder.Services.AddSingleton<IMongoClient>(sp =>
            {
                var connectionString = builder.Configuration.GetConnectionString("MongoDb");
                return new MongoClient(connectionString);
            });

            builder.Services.AddMinio(cfg =>
            {
                cfg.WithEndpoint(builder.Configuration.GetSection("MinIOConnection")["Endpoint"]);
                cfg.WithCredentials(builder.Configuration.GetSection("MinIOConnection")["User"], builder.Configuration.GetSection("MinIOConnection")["Password"]);
                cfg.WithSSL(builder.Configuration.GetSection("MinIOConnection").GetValue<bool>("SSL"));
            });


            builder.Services.AddSingleton<ProductRepository>();
            builder.Services.AddSingleton<ProductService>();
            builder.Services.AddSingleton<ClientRepository>();
            builder.Services.AddSingleton<ClientService>();



            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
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
