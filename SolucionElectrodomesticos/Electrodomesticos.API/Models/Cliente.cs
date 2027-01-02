using System.ComponentModel.DataAnnotations;

namespace Electrodomesticos.API.Models
{
    public class Cliente
    {
        [Key]
        public int IdCliente { get; set; }

        // ... aquí siguen tus demás propiedades (Nombre, Apellido, etc.)
    }
}
