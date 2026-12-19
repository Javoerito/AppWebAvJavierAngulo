using Microsoft.AspNetCore.Mvc;
using MicroserviceSongControllerV5.DTOs;
using MicroserviceSongControllerV5.Services;

namespace MicroserviceSongControllerV5.Controllers;

/// <summary>
/// Controlador REST de canciones. Ruta base: api/songs.
/// [ApiController] activa validación automática del modelo y respuestas 400 estándar.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SongsController : ControllerBase
{
    private readonly ISongService _service;

    // ISongService se inyecta por constructor (registrado con AddScoped en Program.cs).
    public SongsController(ISongService service)
    {
        _service = service;
    }

    /// <summary>Obtiene todas las canciones.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SongDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<SongDto>>> GetAll()
    {
        var songs = await _service.GetAllAsync();
        return Ok(songs);
    }

    /// <summary>Obtiene una canción por su ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SongDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SongDto>> GetById(int id)
    {
        var song = await _service.GetByIdAsync(id);
        return song is null ? NotFound() : Ok(song);
    }

    /// <summary>Crea una nueva canción.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(SongDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SongDto>> Create([FromBody] CreateSongDto dto)
    {
        var created = await _service.CreateAsync(dto);
        // 201 Created + cabecera Location apuntando a GetById.
        return CreatedAtAction(nameof(GetById), new { id = created.SongId }, created);
    }

    /// <summary>Actualiza una canción existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSongDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        return updated ? NoContent() : NotFound();
    }

    /// <summary>Elimina una canción.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
