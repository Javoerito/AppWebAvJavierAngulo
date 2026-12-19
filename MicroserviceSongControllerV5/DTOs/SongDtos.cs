using System.ComponentModel.DataAnnotations;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.DTOs;

/// <summary>Datos para crear una canción. [ApiController] los valida automáticamente (400 si fallan).</summary>
public class CreateSongDto
{
    [Required(ErrorMessage = "SongName es obligatorio.")]
    [StringLength(50, ErrorMessage = "SongName no puede superar los 50 caracteres.")]
    public string SongName { get; set; } = string.Empty;

    [Required(ErrorMessage = "SongPath es obligatorio.")]
    [StringLength(255, ErrorMessage = "SongPath no puede superar los 255 caracteres.")]
    public string SongPath { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Plays debe ser mayor o igual a 0.")]
    public int? Plays { get; set; }
}

/// <summary>Datos para actualizar una canción (mismas reglas que al crear).</summary>
public class UpdateSongDto : CreateSongDto
{
}

/// <summary>Datos que devuelve la API (no se expone la entidad directamente).</summary>
public record SongDto(int SongId, string SongName, string SongPath, int? Plays);

/// <summary>Métodos de extensión para convertir entre entidad y DTOs.</summary>
public static class SongMappings
{
    public static SongDto ToDto(this Song song) =>
        new(song.SongId, song.SongName, song.SongPath, song.Plays);
}
