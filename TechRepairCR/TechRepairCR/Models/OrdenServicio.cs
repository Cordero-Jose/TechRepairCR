using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechRepairCR.Models
{
    public class OrdenServicio
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El cliente es obligatorio.")]
        public int ClienteId { get; set; }

        public Cliente? Cliente { get; set; }

        [Required(ErrorMessage = "El tipo de servicio es obligatorio.")]
        public int TipoServicioId { get; set; }

        public TipoServicio? TipoServicio { get; set; }

        [Required(ErrorMessage = "El equipo es obligatorio.")]
        [StringLength(150)]
        public string Equipo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción del problema es obligatoria.")]
        [StringLength(1000)]
        public string DescripcionProblema { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "999999999999999.99", ErrorMessage = "El costo estimado debe ser mayor a cero.")]
        [Column(TypeName = "decimal(18,2)")]
        [DataType(DataType.Currency)]
        public decimal CostoEstimado { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime FechaIngreso { get; set; } = DateTime.Now;

        [DataType(DataType.DateTime)]
        public DateTime? FechaEntrega { get; set; }

        public EstadoOrden Estado { get; set; } = EstadoOrden.Pendiente;
    }
}
