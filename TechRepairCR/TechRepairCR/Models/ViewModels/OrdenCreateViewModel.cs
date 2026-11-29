using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TechRepairCR.Models.ViewModels
{
    public class OrdenCreateViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un cliente.")]
        [Display(Name = "Cliente")]
        public int? ClienteId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un tipo de servicio.")]
        [Display(Name = "Tipo de servicio")]
        public int? TipoServicioId { get; set; }

        [Required(ErrorMessage = "El equipo es obligatorio.")]
        [StringLength(150)]
        public string Equipo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción del problema es obligatoria.")]
        [StringLength(1000)]
        [Display(Name = "Descripción del problema")]
        public string DescripcionProblema { get; set; } = string.Empty;

        [Required(ErrorMessage = "El costo estimado es obligatorio.")]
        [Range(typeof(decimal), "0.01", "999999999999999.99", ErrorMessage = "El costo estimado debe ser mayor a cero.")]
        [DataType(DataType.Currency)]
        [Display(Name = "Costo estimado")]
        public decimal? CostoEstimado { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> Clientes { get; set; } = [];

        [ValidateNever]
        public IEnumerable<SelectListItem> TiposServicio { get; set; } = [];
    }
}
