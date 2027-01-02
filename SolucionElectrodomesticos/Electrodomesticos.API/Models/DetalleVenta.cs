using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Electrodomesticos.API.Models
{
    public class DetalleVenta
    {
        [Key]
        public int IdDetalle { get; set; }

        public int Cantidad { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioUnitario { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Subtotal { get; set; }

        // Llave foránea hacia Venta
        public int IdVenta { get; set; }

        [ForeignKey("IdVenta")]
        public Venta? Venta { get; set; }

        // Llave foránea hacia Producto
        public int IdProducto { get; set; }

        [ForeignKey("IdProducto")]
        public Producto? Producto { get; set; }
    }
}