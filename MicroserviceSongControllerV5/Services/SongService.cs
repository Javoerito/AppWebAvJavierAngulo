using MicroserviceSongControllerV5.DTOs;
using MicroserviceSongControllerV5.Models;
using MicroserviceSongControllerV5.Repositories;

namespace MicroserviceSongControllerV5.Services;

/// <summary>
/// Lógica de negocio: convierte DTOs en entidades y delega el acceso a datos al repositorio.
/// </summary>
public class SongService : ISongService
{
    private readonly ISongRepository _repository;

    // El repositorio llega por constructor (inyección de dependencias).
    public SongService(ISongRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<SongDto>> GetAllAsync()
    {
        var songs = await _repository.GetAllAsync();
        return songs.Select(s => s.ToDto());
    }

    public async Task<SongDto?> GetByIdAsync(int id)
    {
        var song = await _repository.GetByIdAsync(id);
        return song?.ToDto();
    }

    public async Task<SongDto> CreateAsync(CreateSongDto dto)
    {
        var song = new Song
        {
            SongName = dto.SongName.Trim(),
            SongPath = dto.SongPath.Trim(),
            Plays = dto.Plays ?? 0
        };

        var created = await _repository.CreateAsync(song);
        return created.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, UpdateSongDto dto)
    {
        var song = await _repository.GetByIdAsync(id);
        if (song is null) return false;

        song.SongName = dto.SongName.Trim();
        song.SongPath = dto.SongPath.Trim();
        song.Plays = dto.Plays ?? song.Plays;

        await _repository.UpdateAsync(song);
        return true;
    }

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);
}
