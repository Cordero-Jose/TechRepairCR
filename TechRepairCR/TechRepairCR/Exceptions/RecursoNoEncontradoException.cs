namespace TechRepairCR.Exceptions
{
    /// <summary>Se lanza cuando un recurso solicitado no existe.</summary>
    public class RecursoNoEncontradoException(string message) : Exception(message)
    {
        public RecursoNoEncontradoException(string recurso, int id)
            : this($"{recurso} con Id {id} no fue encontrado.")
        {
        }
    }
}
