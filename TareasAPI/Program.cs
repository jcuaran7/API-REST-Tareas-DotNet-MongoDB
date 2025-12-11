using TareasAPI.Models;
using TareasAPI.Services;
using TareasAPI.Repositories;
using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);

// Configurar Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar validación automática
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = false;
});

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ⭐ INYECCIÓN DE DEPENDENCIAS - MongoDB
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    return new MongoClient("mongodb://localhost:27017");
});

builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();
    return client.GetDatabase("Tareas");
});

// ⭐ INYECCIÓN DE DEPENDENCIAS - Repository y Service
builder.Services.AddScoped<ITareaRepository, TareaRepository>();
builder.Services.AddScoped<ITareaService, TareaService>();

var app = builder.Build();

// Configurar Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

// ========== ENDPOINTS ==========

// GET: Obtener todas las tareas
app.MapGet("/tareas", (ITareaService service) =>
{
    return Results.Ok(service.ObtenerTodas());
});

// GET: Obtener tarea por ID
app.MapGet("/tareas/{id}", (string id, ITareaService service) =>
{
    var tarea = service.ObtenerPorId(id);
    return tarea != null ? Results.Ok(tarea) : Results.NotFound();
});

// POST: Crear nueva tarea
app.MapPost("/tareas", (Tarea tarea, ITareaService service) =>
{
    var validationResults = new List<ValidationResult>();
    var context = new ValidationContext(tarea);

    if (!Validator.TryValidateObject(tarea, context, validationResults, true))
    {
        var errores = validationResults.Select(v => v.ErrorMessage);
        return Results.BadRequest(new { Errores = errores });
    }

    var nuevaTarea = service.Crear(tarea);
    return Results.Created($"/tareas/{nuevaTarea.Id}", nuevaTarea);
});

// PUT: Actualizar tarea
app.MapPut("/tareas/{id}", (string id, Tarea tareaActualizada, ITareaService service) =>
{
    var validationResults = new List<ValidationResult>();
    var context = new ValidationContext(tareaActualizada);

    if (!Validator.TryValidateObject(tareaActualizada, context, validationResults, true))
    {
        var errores = validationResults.Select(v => v.ErrorMessage);
        return Results.BadRequest(new { Errores = errores });
    }

    var resultado = service.Actualizar(id, tareaActualizada);
    return resultado != null ? Results.Ok(resultado) : Results.NotFound();
});

// DELETE: Eliminar tarea
app.MapDelete("/tareas/{id}", (string id, ITareaService service) =>
{
    var eliminado = service.Eliminar(id);
    return eliminado ? Results.NoContent() : Results.NotFound();
});

// GET: Filtrar por prioridad
app.MapGet("/tareas/prioridad/{prioridad}", (string prioridad, ITareaService service) =>
{
    return Results.Ok(service.ObtenerPorPrioridad(prioridad));
});

// GET: Buscar por palabra
app.MapGet("/tareas/buscar", (string palabra, ITareaService service) =>
{
    return Results.Ok(service.Buscar(palabra));
});

// GET: Tareas pendientes
app.MapGet("/tareas/pendientes", (ITareaService service) =>
{
    return Results.Ok(service.ObtenerPendientes());
});

// PATCH: Marcar como completada
app.MapPatch("/tareas/{id}/completar", (string id, ITareaService service) =>
{
    var completado = service.MarcarCompletada(id);
    return completado ? Results.Ok() : Results.NotFound();
});

app.Run();
