using GameWish.Api.Storage;
using Microsoft.OpenApi;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

public static class ApplicationServiceCollectionExtension
{
    public static IServiceCollection AddServiceCollection(this IServiceCollection services, ConfigurationManager configuration)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "GameWish API",
                Version = "v1",
                Description = "A RESTful ASP.NET Core Web API for managing a game library."
            }));

        services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });

        // Db Config
        var connectionString = configuration.GetConnectionString("GameWish") ?? throw new InvalidOperationException("Connection string 'GameWish' was not found.");
        services.AddDbContext<SqliteDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IStorage, SqliteEfStorage>();

        // Read allowed origins from appsettings.json
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        services.AddCors(options =>
        {
            options.AddPolicy("CorsPolicy", policy =>
            {
                policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod();
            });
        });

        return services;
    }
}