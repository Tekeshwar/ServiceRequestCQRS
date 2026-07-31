using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ServiceRequestCQRS.BackgroundServices;
using ServiceRequestCQRS.Behaviors;
using ServiceRequestCQRS.Data;
using ServiceRequestCQRS.Middleware;
using ServiceRequestCQRS.Publishers;
using ServiceRequestCQRS.Repositories;
using ServiceRequestCQRS.UnitOfWork;
using System;

var builder = WebApplication.CreateBuilder(args);

#region Register Services

// Registers MVC Controllers
builder.Services.AddControllers();

// Swagger/OpenAPI (API documentation)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registers all FluentValidation validators from this assembly
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Registers MediatR handlers (Commands & Queries)
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

// Register Pipeline Behaviors
// Execution Order:
// Request
//   ↓
// LoggingBehavior
//   ↓
// ValidationBehavior
//   ↓
// Handler
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// SQL Server DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository Registration
builder.Services.AddScoped<IServiceRequestRepository, ServiceRequestRepository>();
builder.Services.AddScoped<IServiceRequestSummaryRepository, ServiceRequestSummaryRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IOutboxRepository, OutboxRepository>();
builder.Services.AddScoped<IEventPublisher, FakeEventPublisher>();
builder.Services.AddHostedService<OutboxProcessor>();
#endregion

var app = builder.Build();

#region Middleware Pipeline

// Global Exception Middleware
// Should be first so it can catch exceptions from all subsequent middleware.
app.UseMiddleware<ExceptionMiddleware>();

// Swagger should only be enabled in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

// Authentication Middleware
// (We'll enable this later when we implement JWT Authentication)
// app.UseAuthentication();

// Authorization Middleware
// Checks whether the authenticated user has permission to access the endpoint.
app.UseAuthorization();

// Maps controller endpoints
app.MapControllers();

#endregion

app.Run();