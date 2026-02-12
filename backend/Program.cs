using Clinic.Application;
using Clinic.Application.Auth;
using Clinic.Infrastructure;
using Clinic.Infrastructure.Persistence;
using Clinic.Infrastructure.Seeding;
using Clinic.WebApi.Filters;
using Clinic.WebApi.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationActionFilter>();
});

builder.Services.AddOpenApi();

// Add Application and Infrastructure layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Add authentication services
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<DatabaseSeeder>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:3001")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .WithExposedHeaders("X-Tenant-Id")
              .AllowCredentials();
    });
});

var app = builder.Build();

// Check for seed command
if (args.Contains("--seed"))
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
    await dbContext.Database.MigrateAsync();

    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync();
    return;
}

// Apply migrations on startup (for development)
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
    await dbContext.Database.MigrateAsync();

    app.MapOpenApi();
}

// Configure the HTTP request pipeline
app.UseExceptionHandling();
app.UseHttpsRedirection();
app.UseCors();
app.UseJwtAuthentication();
app.UseTenantMiddleware();
app.MapControllers();

app.Run();
