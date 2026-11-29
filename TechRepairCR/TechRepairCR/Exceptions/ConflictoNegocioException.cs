namespace TechRepairCR.Exceptions
{
    /// <summary>Se lanza cuando la operación entra en conflicto con el estado actual del recurso.</summary>
    public class ConflictoNegocioException(string message) : Exception(message)
    {
    }
}
