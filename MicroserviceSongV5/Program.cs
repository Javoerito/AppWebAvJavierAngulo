using Microsoft.EntityFrameworkCore;
using MicroserviceSongV5.Data;
using MicroserviceSongV5.Endpoints;
using MicroserviceSongV5.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ---------- Servicios (contenedor de inyección de dependencias) ----------

// DbContext con SQL Server; la cadena de conexión está en appsettings.json.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositorio: una instancia por petición HTTP (Scoped).
builder.Services.AddScoped<ISongRepository, SongRepository>();

// CORS abierto para que cualquier cliente pueda consumir la API.
builder.Services.AddCors(options =>
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

// Respuestas de error estándar (ProblemDetails) para el manejador global de excepciones.
builder.Services.AddProblemDetails();

// Swagger UI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ---------- Pipeline HTTP (middleware) ----------

// Captura cualquier excepción no controlada y responde con ProblemDetails (500).
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Disponible en /swagger
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");

// Redirige la raíz a Swagger para probar rápido.
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

// Rutas CRUD de canciones.
app.MapSongEndpoints();

app.Run();
