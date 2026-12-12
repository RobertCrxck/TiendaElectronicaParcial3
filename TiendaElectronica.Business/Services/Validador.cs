using System.ComponentModel.DataAnnotations;
namespace TiendaElectronica.Business.Services;

public static class Validador
{
    // Valida las Data Annotations de la entidad; lanza InvalidOperationException con los mensajes.
    public static void Validar(object entidad)
    {
        var contexto = new ValidationContext(entidad);
        var errores = new List<ValidationResult>();
        if (!Validator.TryValidateObject(entidad, contexto, errores, true))
        {
            throw new InvalidOperationException(
                string.Join(Environment.NewLine, errores.Select(e => e.ErrorMessage)));
        }
    }
}
