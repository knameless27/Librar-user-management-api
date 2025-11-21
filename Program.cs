using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using LibraryUserManagementAPI.Repositories;
using LibraryUserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register repository (in-memory)
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();

var app = builder.Build();

// Use middleware
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<SimpleAuthMiddleware>(); // Simple API key auth (for demo)

// Enable swagger in all environments (you can restrict it if you want)
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
