using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Repositories;

/// <summary>Contrato de acceso a datos para canciones (se inyecta como interfaz).</summary>
public interface ISongRepository
{
    Task<List<Song>> GetAllAsync();
    Task<Song?> GetByIdAsync(int id);
    Task<Song> CreateAsync(Song song);
    Task UpdateAsync(Song song);
    Task<bool> DeleteAsync(int id);
}
