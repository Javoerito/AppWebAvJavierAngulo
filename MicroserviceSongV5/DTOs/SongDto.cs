using System.ComponentModel.DataAnnotations;
using MicroserviceSongV5.Models;

namespace MicroserviceSongV5.DTOs;

/// <summary>Datos que envía el cliente para crear o actualizar una canción.</summary>
public class SongRequestDto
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

/// <summary>Datos que devuelve la API (no se expone la entidad directamente).</summary>
public record SongDto(int SongId, string SongName, string SongPath, int? Plays);

/// <summary>Métodos de extensión para convertir entre entidad y DTOs.</summary>
public static class SongMappings
{
    public static SongDto ToDto(this Song song) =>
        new(song.SongId, song.SongName, song.SongPath, song.Plays);

    public static Song ToEntity(this SongRequestDto dto) => new()
    {
        SongName = dto.SongName.Trim(),
        SongPath = dto.SongPath.Trim(),
        Plays = dto.Plays ?? 0
    };

    public static void ApplyTo(this SongRequestDto dto, Song song)
    {
        song.SongName = dto.SongName.Trim();
        song.SongPath = dto.SongPath.Trim();
        song.Plays = dto.Plays ?? song.Plays;
    }
}
