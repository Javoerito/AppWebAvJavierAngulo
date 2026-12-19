using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MicroserviceSongControllerV5.Models;

/// <summary>
/// Entidad que representa la tabla TBL_SONG de la base de datos BDD_PoliMusic.
/// Los atributos [Table] y [Column] enlazan las propiedades C# con las columnas SQL.
/// </summary>
[Table("TBL_SONG")]
public class Song
{
    // ID_SONG es IDENTITY(1,1): lo genera SQL Server, no se envía al insertar.
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("ID_SONG")]
    public int SongId { get; set; }

    [Required]
    [StringLength(50)]
    [Column("SONG_NAME", TypeName = "varchar(50)")]
    public string SongName { get; set; } = string.Empty;

    [Required]
    [StringLength(255)]
    [Column("SONG_PATH", TypeName = "varchar(255)")]
    public string SongPath { get; set; } = string.Empty;

    // PLAYS acepta NULL en la tabla, por eso es int? en C#.
    [Column("PLAYS")]
    public int? Plays { get; set; }
}
