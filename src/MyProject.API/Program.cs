var builder = WebApplication.CreateBuilder(args);

//DI (services)
builder.Services.AddControllers();

var app = builder.Build();

//Routing
app.MapControllers();

//Start listening
app.Run();