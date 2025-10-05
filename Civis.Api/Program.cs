using Civis.Api.Endpoints;
using Civis.Application;
using Civis.Infrastructure;
using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Connection string desde appsettings.json
var connectionString = builder.Configuration.GetConnectionString("MySql");

// 🔹 Registrar capas
builder.Services
    .AddApplication()
    .AddMySqlInfrastructure(connectionString);

// 🔹 Servicios propios de la API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 🔹 Middleware básicos
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 🔹 Registrar endpoints
app.MapUsuarioEndpoints();

app.Run();
