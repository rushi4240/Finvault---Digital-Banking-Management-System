using FinVault.User.Application;
using FinVault.User.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Application Layer
builder.Services.AddApplication();

// Database Connection String
var connectionString = builder.Configuration
    .GetConnectionString("UserDatabase")
    ?? throw new InvalidOperationException(
        "UserDatabase connection string is missing.");

// Infrastructure Layer
builder.Services.AddInfrastructure(connectionString);

var app = builder.Build();

// HTTP Request Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();