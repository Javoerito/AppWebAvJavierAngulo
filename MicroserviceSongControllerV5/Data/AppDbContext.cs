using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Data;

/// <summary>
/// DbContext de Entity Framework Core. Se registra en Program.cs con AddDbContext
/// y se inyecta en los repositorios (inyección de dependencias).
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Cada DbSet representa una tabla; aquí TBL_SONG.
    public DbSet<Song> Songs => Set<Song>();
}
