using Microsoft.EntityFrameworkCore;
using DotnetPostgresApp.Data;

var builder = WebApplication.CreateBuilder(args);

// Configure Postgres connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
var app = builder.Build();
app.MapGet("/hc", () =>
{
    return Results.Json(new { status = "healthy", timestamp = DateTime.UtcNow });
});

app.MapControllers();
app.Run();