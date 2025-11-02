using FluentValidation;
using FluentValidation.AspNetCore;
using Flow.Api.Application.Mappings;
using Flow.Api.Application.Services;
using Flow.Api.Application.Validators;
using Flow.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Serilog configuration
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Flow API",
        Version = "v1",
        Description = "Product Variant and Bundle Management API"
    });
});

// Database configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    // Use SQLite for development
    connectionString = "Data Source=flow.db";
}

builder.Services.AddDbContext<FlowDbContext>(options =>
{
    if (builder.Environment.IsDevelopment())
    {
        options.UseSqlite(connectionString, sqliteOptions =>
        {
            // Configure query splitting behavior to avoid warnings for multiple collection includes
            sqliteOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
        });
    }
    else
    {
        options.UseSqlServer(connectionString, sqlServerOptions =>
        {
            // Configure query splitting behavior to avoid warnings for multiple collection includes
            sqlServerOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
        });
    }
});

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductRequestValidator>();
builder.Services.AddFluentValidationAutoValidation();

// Application services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IVariantService, VariantService>();
builder.Services.AddScoped<IBundleService, BundleService>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Auto-create/migrate database on startup
using var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<FlowDbContext>();
try
{
    // Try to migrate database (for production and when migrations exist)
    // If no migrations exist, fallback to EnsureCreated (development only)
    try
    {
        dbContext.Database.Migrate();
    }
    catch (InvalidOperationException)
    {
        // No migrations found, use EnsureCreated (development fallback)
        if (app.Environment.IsDevelopment())
        {
            Log.Warning("No migrations found, using EnsureCreated() for development");
            dbContext.Database.EnsureCreated();
        }
        else
        {
            throw new InvalidOperationException("Database migrations are required for production. Run 'dotnet ef migrations add InitialCreate' first.");
        }
    }
    
    // Seed data (development only)
    if (app.Environment.IsDevelopment())
    {
        DataSeeder.SeedData(dbContext);
    }
}
catch (Exception ex)
{
    Log.Error(ex, "An error occurred while migrating or seeding the database");
}

app.UseCors("AllowAngular");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

