using FlowForge.Auth.Application.Interfaces;
using FlowForge.Auth.Application.Services;
using FlowForge.Auth.Application.Validators;
using FlowForge.Auth.Domain.Interfaces;
using FlowForge.Auth.Infrastructure.Repositories;
using FlowForge.Shared.Infrastructure.CosmosDb;
using FluentValidation;
using FluentValidation.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ========================================
// 1. Configure Serilog (Structured Logging)
// ========================================
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// ========================================
// 2. Add Controllers & API Documentation
// ========================================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "FlowForge Auth API",
        Version = "v1",
        Description = "User authentication and management API for FlowForge platform"
    });
});

// ========================================
// 3. Add FluentValidation
// ========================================
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateUserRequestValidator>();

// ========================================
// 4. Configure Cosmos DB
// ========================================
builder.Services.AddCosmosDb(builder.Configuration);

// ========================================
// 5. Register Repositories
// ========================================
builder.Services.AddScoped<IUserRepository, UserRepository>();

// ========================================
// 6. Register Application Services
// ========================================
builder.Services.AddScoped<IUserService, UserService>();

// ========================================
// 7. Configure CORS (for development)
// ========================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// ========================================
// Middleware Pipeline
// ========================================

// Swagger in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

// ========================================
// Start Application
// ========================================
try
{
    Log.Information("Starting FlowForge Auth API");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application startup failed");
}
finally
{
    Log.CloseAndFlush();
}