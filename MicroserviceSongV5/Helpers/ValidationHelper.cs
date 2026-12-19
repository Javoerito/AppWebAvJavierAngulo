using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongV5.Helpers;

/// <summary>
/// Las Minimal APIs no validan DataAnnotations automáticamente, así que lo hacemos
/// a mano con System.ComponentModel.DataAnnotations.Validator.
/// </summary>
public static class ValidationHelper
{
    public static bool TryValidate<T>(T model, out Dictionary<string, string[]> errors) where T : notnull
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model);
        var isValid = Validator.TryValidateObject(model, context, results, validateAllProperties: true);

        // Agrupa los mensajes por nombre de propiedad: { "SongName": ["..."] }
        errors = results
            .SelectMany(r => (r.MemberNames.Any() ? r.MemberNames : new[] { string.Empty })
                .Select(member => (Member: member, Message: r.ErrorMessage ?? "Valor inválido.")))
            .GroupBy(x => x.Member)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Message).ToArray());

        return isValid;
    }
}
