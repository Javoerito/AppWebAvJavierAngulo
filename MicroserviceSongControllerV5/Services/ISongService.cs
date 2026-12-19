using MicroserviceSongControllerV5.DTOs;

namespace MicroserviceSongControllerV5.Services;

/// <summary>Contrato de la capa de negocio. El controlador depende de esta interfaz, no de la clase concreta.</summary>
public interface ISongService
{
    Task<IEnumerable<SongDto>> GetAllAsync();
    Task<SongDto?> GetByIdAsync(int id);
    Task<SongDto> CreateAsync(CreateSongDto dto);
    Task<bool> UpdateAsync(int id, UpdateSongDto dto);
    Task<bool> DeleteAsync(int id);
}
