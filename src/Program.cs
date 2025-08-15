using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Registrar tu servicio
builder.Services.AddSingleton<ScreenshotService>();

// Agregar soporte para controladores
builder.Services.AddControllers();

var app = builder.Build();

// Mapear los controladores (endpoints)
app.MapControllers();

app.Run();