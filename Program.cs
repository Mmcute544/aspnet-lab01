using System.Runtime.CompilerServices;
using CustomerManagement.Api.Models;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

//Doc cau hinh appsettings.json vao class SystemConfig
builder.Services.Configure<SystemConfig>(
    builder.Configuration.GetSection("SystemConfig")
);

//Controller, Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

//Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

//Map controller
app.MapControllers();

//API
app.MapGet("/", () => "Customer Management API");
app.MapGet("/health", () => new { Status = "Healthy", Timestamp = DateTime.Now});
app.MapGet("/config", (IOptions<SystemConfig> config) =>
{
    return config.Value;
});

app.MapGet("/env", (IWebHostEnvironment env) =>
{
    return new
    {
        Environment = env.EnvironmentName,
        IsDevelopment = env.IsDevelopment()
    };
});

app.Run();