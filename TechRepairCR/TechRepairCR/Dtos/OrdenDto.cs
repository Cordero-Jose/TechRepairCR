using TechRepairCR.Models;

namespace TechRepairCR.Dtos
{
    /// <summary>Datos de salida de una orden de servicio.</summary>
    public class OrdenDto
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string? ClienteNombre { get; set; }
        public int TipoServicioId { get; set; }
        public string? TipoServicioNombre { get; set; }
        public string Equipo { get; set; } = string.Empty;
        public string DescripcionProblema { get; set; } = string.Empty;
        public decimal CostoEstimado { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaEntrega { get; set; }
        public string Estado { get; set; } = string.Empty;

        public static OrdenDto FromEntity(OrdenServicio orden) => new()
        {
            Id = orden.Id,
            ClienteId = orden.ClienteId,
            ClienteNombre = orden.Cliente?.Nombre,
            TipoServicioId = orden.TipoServicioId,
            TipoServicioNombre = orden.TipoServicio?.Nombre,
            Equipo = orden.Equipo,
            DescripcionProblema = orden.DescripcionProblema,
            CostoEstimado = orden.CostoEstimado,
            FechaIngreso = orden.FechaIngreso,
            FechaEntrega = orden.FechaEntrega,
            Estado = orden.Estado.ToString()
        };
    }
}
