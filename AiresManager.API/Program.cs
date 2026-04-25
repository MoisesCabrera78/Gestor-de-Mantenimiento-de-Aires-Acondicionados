using AiresManager.Application.Contracts;
using AiresManager.Application.Mapping;
using AiresManager.Application.Services;
using AiresManager.Domain.Entities;
using AiresManager.Infrastructure.Contracts;
using AiresManager.Infrastructure.Repositories;
using AiresManager.Persistence;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ── Base de datos ─────────────────────────────────────────────
builder.Services.AddDbContext<ApplicationDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("MainConnection")));

// ── CORS ──────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        b => b.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// ── Repositorios ──────────────────────────────────────────────
builder.Services.AddScoped<IUnitOfWork,          UnitOfWork>();
builder.Services.AddScoped<IEquipoRepository,    EquipoRepository>();
builder.Services.AddScoped<IServicioRepository,  ServicioRepository>();
builder.Services.AddScoped<IRepository<Cliente>, GenericRepository<Cliente>>();
builder.Services.AddScoped<IRepository<Tecnico>, GenericRepository<Tecnico>>();

// ── Servicios de Aplicación ───────────────────────────────────
builder.Services.AddScoped<IClienteService,  ClienteService>();
builder.Services.AddScoped<ITecnicoService,  TecnicoService>();
builder.Services.AddScoped<IEquipoService,   EquipoService>();
builder.Services.AddScoped<IServicioService, ServicioService>();

// ── AutoMapper ────────────────────────────────────────────────
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

// ── Controllers ───────────────────────────────────────────────
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler      = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddOpenApi();

var app = builder.Build();

// ── Migraciones automáticas ───────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

// ── Swagger / Scalar UI ───────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // disponible en /scalar/v1
}

// ── Archivos estáticos (el frontend) ─────────────────────────
app.UseDefaultFiles();   // sirve index.html por defecto en /
app.UseStaticFiles();    // sirve wwwroot/

app.UseCors("AllowAllOrigins");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
