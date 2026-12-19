using Microsoft.AspNetCore.Http.HttpResults;
using MicroserviceSongV5.DTOs;
using MicroserviceSongV5.Helpers;
using MicroserviceSongV5.Repositories;

namespace MicroserviceSongV5.Endpoints;

/// <summary>
/// Define todas las rutas CRUD de canciones. Se usa un método de extensión
/// para mantener Program.cs limpio.
/// </summary>
public static class SongEndpoints
{
    public static IEndpointRouteBuilder MapSongEndpoints(this IEndpointRouteBuilder app)
    {
        // MapGroup agrupa las rutas bajo el prefijo /api/songs y la etiqueta "Songs" de Swagger.
        var group = app.MapGroup("/api/songs").WithTags("Songs");

        group.MapGet("/", GetAll)
             .WithName("GetAllSongs")
             .WithSummary("Obtiene todas las canciones");

        group.MapGet("/{id:int}", GetById)
             .WithName("GetSongById")
             .WithSummary("Obtiene una canción por su ID");

        group.MapPost("/", Create)
             .WithName("CreateSong")
             .WithSummary("Crea una nueva canción");

        group.MapPut("/{id:int}", Update)
             .WithName("UpdateSong")
             .WithSummary("Actualiza una canción existente");

        group.MapDelete("/{id:int}", Delete)
             .WithName("DeleteSong")
             .WithSummary("Elimina una canción");

        return app;
    }

    // GET /api/songs -> 200
    private static async Task<Ok<List<SongDto>>> GetAll(ISongRepository repo)
    {
        var songs = await repo.GetAllAsync();
        return TypedResults.Ok(songs.Select(s => s.ToDto()).ToList());
    }

    // GET /api/songs/{id} -> 200 | 404
    private static async Task<Results<Ok<SongDto>, NotFound>> GetById(int id, ISongRepository repo)
    {
        var song = await repo.GetByIdAsync(id);
        return song is null ? TypedResults.NotFound() : TypedResults.Ok(song.ToDto());
    }

    // POST /api/songs -> 201 (con cabecera Location) | 400
    private static async Task<Results<Created<SongDto>, ValidationProblem>> Create(
        SongRequestDto dto, ISongRepository repo)
    {
        if (!ValidationHelper.TryValidate(dto, out var errors))
            return TypedResults.ValidationProblem(errors);

        var created = await repo.CreateAsync(dto.ToEntity());
        return TypedResults.Created($"/api/songs/{created.SongId}", created.ToDto());
    }

    // PUT /api/songs/{id} -> 204 | 400 | 404
    private static async Task<Results<NoContent, NotFound, ValidationProblem>> Update(
        int id, SongRequestDto dto, ISongRepository repo)
    {
        if (!ValidationHelper.TryValidate(dto, out var errors))
            return TypedResults.ValidationProblem(errors);

        var song = await repo.GetByIdAsync(id);
        if (song is null) return TypedResults.NotFound();

        dto.ApplyTo(song);
        await repo.UpdateAsync(song);
        return TypedResults.NoContent();
    }

    // DELETE /api/songs/{id} -> 204 | 404
    private static async Task<Results<NoContent, NotFound>> Delete(int id, ISongRepository repo)
    {
        var deleted = await repo.DeleteAsync(id);
        return deleted ? TypedResults.NoContent() : TypedResults.NotFound();
    }
}
