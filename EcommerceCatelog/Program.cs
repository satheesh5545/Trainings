using EcommerceCatelog;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<CatalogDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
           .EnableSensitiveDataLogging()
           .LogTo(Console.WriteLine, LogLevel.Information)
);
var app = builder.Build();

// Read-only product catalog (no tracking)
app.MapGet("/products", async (CatalogDbContext db) =>
    await db.ProductEcommerce.AsNoTracking().ToListAsync());

// Admin Recycle Bin (show soft-deleted products)
app.MapGet("/products/recycle-bin", async (CatalogDbContext db) =>
    await db.ProductEcommerce.IgnoreQueryFilters().Where(p => p.IsDeleted).ToListAsync());

// Bulk discount operation (10% off for a category)
app.MapPost("/products/discount/{category}", async (string category, CatalogDbContext db) =>
{
    await db.ProductEcommerce
        .Where(p => p.Category == category)
        .ExecuteUpdateAsync(setters => setters.SetProperty(
            p => p.Price, p => p.Price * 0.9m));
    return Results.Ok();
});


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
