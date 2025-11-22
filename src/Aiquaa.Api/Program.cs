using Aiquaa.Api.Endpoints;
using Aiquaa.Api.Middleware;
using Aiquaa.Application.Validators;
using Aiquaa.Infrastructure.Persistence;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Prometheus;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Aiquaa Myths API", Version = "v1", Description = "API de Mitos y Leyendas del Paraguay para pruebas de QA" });
});

// Database
// Use PostgreSQL if connection string is present, otherwise SQLite for fallback/local
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    builder.Services.AddDbContext<AiquaaDbContext>(options =>
        options.UseInMemoryDatabase("AiquaaDb")); // Fallback to InMemory if no config, or change to SQLite
}
else
{
    builder.Services.AddDbContext<AiquaaDbContext>(options =>
        options.UseNpgsql(connectionString));
}

// Validators
builder.Services.AddValidatorsFromAssemblyContaining<CreateMythDtoValidator>();

// Exception Handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Prometheus Metrics
app.UseMetricServer(); // Exposes /metrics
app.UseHttpMetrics(); // Captures HTTP metrics

// Endpoints
app.MapMythEndpoints();
app.MapCharacterEndpoints();
app.MapLocationEndpoints();
app.MapGet("/health", () => Results.Ok("Healthy")).WithTags("Health");

// Seeding
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AiquaaDbContext>();
    // db.Database.Migrate(); // Apply migrations if using relational DB
    db.Database.EnsureCreated(); // For simplicity in this demo
    DataSeeder.Seed(db);
}

app.Run();
