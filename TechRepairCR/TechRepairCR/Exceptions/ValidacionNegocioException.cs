namespace TechRepairCR.Exceptions
{
    /// <summary>Se lanza cuando los datos no cumplen una regla de validación de negocio.</summary>
    public class ValidacionNegocioException(string message) : Exception(message)
    {
    }
}
