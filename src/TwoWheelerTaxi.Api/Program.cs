using Microsoft.EntityFrameworkCore;
using TwoWheelerTaxi.Application;
using TwoWheelerTaxi.Infrastructure;
using TwoWheelerTaxi.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Application layer services
builder.Services.AddApplication();

// Infrastructure layer services (includes DbContext, Repositories, MapService)
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "TwoWheelerTaxi API",
        Version = "v1",
        Description = "API for 2-Wheeler Taxi Booking System"
    });
});

var app = builder.Build();

// Apply migrations and seed data in development
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    // Ensure database is created and migrations applied
    await dbContext.Database.MigrateAsync();
    
    // Seed initial data
    await DbSeeder.SeedAsync(dbContext);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TwoWheelerTaxi API v1");
        c.RoutePrefix = string.Empty; // Serve Swagger UI at root
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
