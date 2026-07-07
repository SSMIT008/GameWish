using System.Reflection;
using System.Runtime.InteropServices;
using GameWish.Api.Storage;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "GameWish API",
        Version = "v1",
        Description = "A RESTful ASP.NET Core Web API for managing a game library."
    }));
builder.Services.AddControllers();
builder.Services.AddSingleton<GameStorage>();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();