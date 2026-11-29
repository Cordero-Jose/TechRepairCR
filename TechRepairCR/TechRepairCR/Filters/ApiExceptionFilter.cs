using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TechRepairCR.Exceptions;

namespace TechRepairCR.Filters
{
    /// <summary>
    /// Traduce excepciones de negocio a códigos HTTP y oculta los detalles de errores inesperados.
    /// </summary>
    public class ApiExceptionFilter(ILogger<ApiExceptionFilter> logger) : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            var (status, title, detail) = context.Exception switch
            {
                RecursoNoEncontradoException ex => (StatusCodes.Status404NotFound, "Recurso no encontrado.", ex.Message),
                ValidacionNegocioException ex => (StatusCodes.Status400BadRequest, "Datos inválidos.", ex.Message),
                ConflictoNegocioException ex => (StatusCodes.Status409Conflict, "Conflicto de negocio.", ex.Message),
                _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor.",
                      "Ocurrió un error inesperado. Intente nuevamente más tarde.")
            };

            if (status == StatusCodes.Status500InternalServerError)
            {
                // El detalle completo solo se registra en el log del servidor, nunca se devuelve al cliente.
                logger.LogError(context.Exception, "Error inesperado en la API de órdenes.");
            }

            context.Result = new ObjectResult(new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail
            })
            {
                StatusCode = status
            };
            context.ExceptionHandled = true;
        }
    }
}
