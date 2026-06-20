using AutoMapper;
using Serilog;
using Examen.Application.Interfaces;
using Examen.Application.Mappers;
using Examen.Application.Services;
using Examen.Infrastructure.Data;
using Examen.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using QuestPDF.Infrastructure;
using static Examen.Infrastructure.Messaging.RabbitMqPublisher;
using Examen.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog early
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File("logs/errores.txt", outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level}] {Message}{NewLine}{Exception}", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Cadena de conexión
var cadena = builder.Configuration.GetConnectionString("BdExamen");

// EF Core + sql server
builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(cadena)
);


builder.Services.AddScoped<IEnviosRepository, EnviosRepository>();
builder.Services.AddScoped<IExportacionesRepository, ExportacionesRepository>();
// Services (registra las clases de servicio que inyectas en controladores)


builder.Services.AddScoped<EnviosService>();
//builder.Services.AddScoped<ExportacionesService>();
// AutoMapper: registra los profiles (o assemblies)


builder.Services.AddAutoMapper(cfg => { }, typeof(EnviosProfile));

//builder.Services.AddAutoMapper(cfg => { }, typeof(ExportacionesProfile));

//builder.Services.AddSingleton<IRabbitMqConsumer, RabbitMqConsumer>();
//builder.Services.AddHostedService<ExportacionBackgroundService>();

QuestPDF.Settings.License = LicenseType.Community;

builder.Services.Configure<RabbitMqSettings>(builder.Configuration.GetSection("RabbitMq"));
builder.Services.AddSingleton<IRabbitMqPublisher, RabbitMqPublisher>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
