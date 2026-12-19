using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Repositories;

/// <summary>Implementación del repositorio usando EF Core (todo asíncrono).</summary>
public class SongRepository : ISongRepository
{
    private readonly AppDbContext _context;

    // El DbContext llega por constructor (inyección de dependencias).
    public SongRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Song>> GetAllAsync() =>
        // AsNoTracking: solo lectura, más rápido porque EF no rastrea los cambios.
        await _context.Songs.AsNoTracking().OrderBy(s => s.SongId).ToListAsync();

    public async Task<Song?> GetByIdAsync(int id) =>
        await _context.Songs.FindAsync(id);

    public async Task<Song> CreateAsync(Song song)
    {
        _context.Songs.Add(song);
        await _context.SaveChangesAsync(); // Aquí SQL Server genera el ID_SONG.
        return song;
    }

    public async Task UpdateAsync(Song song)
    {
        _context.Songs.Update(song);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var song = await _context.Songs.FindAsync(id);
        if (song is null) return false;

        _context.Songs.Remove(song);
        await _context.SaveChangesAsync();
        return true;
    }
}
