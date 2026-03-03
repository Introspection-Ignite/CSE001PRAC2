using MyProject.Logic.Interfaces;     
using MyProject.Logic.Services;        
using MyProject.Infrastructure.Repositories;  
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

//DI (services)

// The Greeting service can refresh for each user to provide a custom greeting
builder.Services.AddScoped<IGreetingService, GreetingService>();
// The Greeting repository data should remain in memory for the entire app lifespan as it is not stored externally.
builder.Services.AddSingleton<IGreetingRepository, InMemoryGreetingRepository>();

builder.Services.AddControllers();

var app = builder.Build();

//Routing
app.MapControllers();

//Start listening
app.Run();