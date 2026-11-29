using System.ComponentModel.DataAnnotations;

namespace TechRepairCR.Dtos
{
    /// <summary>Datos de entrada para registrar (POST) o actualizar (PUT) una orden.</summary>
    public class OrdenRequestDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "ClienteId es obligatorio.")]
        public int ClienteId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "TipoServicioId es obligatorio.")]
        public int TipoServicioId { get; set; }

        [Required(ErrorMessage = "El equipo es obligatorio.")]
        [StringLength(150)]
        public string Equipo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción del problema es obligatoria.")]
        [StringLength(1000)]
        public string DescripcionProblema { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "999999999999999.99", ErrorMessage = "El costo estimado debe ser mayor a cero.")]
        public decimal CostoEstimado { get; set; }
    }
}
