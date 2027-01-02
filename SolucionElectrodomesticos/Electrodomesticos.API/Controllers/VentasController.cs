using Electrodomesticos.API.Data;
using Electrodomesticos.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Electrodomesticos.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VentasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Venta>>> GetVentas()
        {
            return await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles!)
                    .ThenInclude(d => d.Producto)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Venta>> GetVenta(int id)
        {
            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles!)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(v => v.IdVenta == id);

            if (venta == null) return NotFound();
            return venta;
        }

        [HttpPost]
        public async Task<ActionResult<Venta>> PostVenta(Venta venta)
        {
            venta.Fecha = DateTime.Now;
            decimal totalVenta = 0;

            if (venta.Detalles != null)
            {
                foreach (var detalle in venta.Detalles)
                {
                    var producto = await _context.Productos.FindAsync(detalle.IdProducto);
                    if (producto == null)
                        return BadRequest($"No existe el producto con ID {detalle.IdProducto}.");

                    if (producto.Stock < detalle.Cantidad)
                        return BadRequest($"Stock insuficiente para el producto: {producto.Nombre}.");

                    producto.Stock -= detalle.Cantidad;
                    detalle.PrecioUnitario = producto.Precio;
                    detalle.Subtotal = producto.Precio * detalle.Cantidad;
                    totalVenta += detalle.Subtotal;
                }
            }

            venta.Total = totalVenta;
            _context.Ventas.Add(venta);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetVenta), new { id = venta.IdVenta }, venta);
        }
    }
}