using GameWish.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddServiceCollection(builder.Configuration);
var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.UseConfigMiddleware();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors("CorsPolicy");
app.MapControllers();
app.MapFallbackToController("Index", "Fallback");
app.Run();