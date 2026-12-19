using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Middleware;
using MicroserviceSongControllerV5.Repositories;
using MicroserviceSongControllerV5.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- Servicios (contenedor de inyección de dependencias) ----------

// Habilita el uso de controladores (clases con [ApiController]).
builder.Services.AddControllers();

// DbContext con SQL Server; la cadena de conexión está en appsettings.json.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Interfaz -> implementación. Scoped = una instancia por petición HTTP.
// El controlador recibe ISongService por constructor.
builder.Services.AddScoped<ISongRepository, SongRepository>();
builder.Services.AddScoped<ISongService, SongService>();

// CORS abierto para que cualquier cliente pueda consumir la API.
builder.Services.AddCors(options =>
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

// Swagger UI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ---------- Pipeline HTTP (middleware) ----------

// Manejo global de excepciones (primero, para capturar errores de todo lo demás).
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Disponible en /swagger
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();

// Redirige la raíz a Swagger para probar rápido.
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

// Conecta los controladores con sus rutas.
app.MapControllers();

app.Run();
