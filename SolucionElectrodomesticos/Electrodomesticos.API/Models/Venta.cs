using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Electrodomesticos.API.Models
{
    public class Venta
    {
        [Key]
        public int IdVenta { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        // Llave foránea hacia Cliente
        public int IdCliente { get; set; }

        [ForeignKey("IdCliente")]
        public Cliente? Cliente { get; set; }

        // Relación con DetalleVenta (una venta tiene varios detalles)
        public ICollection<DetalleVenta>? Detalles { get; set; }
    }
}