using Electrodomesticos.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json;

namespace Electrodomesticos.MVC.Controllers
{
    public class ProductoController : Controller
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ProductoController(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("ApiElectrodomesticos");
        }

        // LISTAR: /Producto
        public async Task<IActionResult> Index()
        {
            var response = await _http.GetAsync("api/Productos");
            if (!response.IsSuccessStatusCode)
                return View(new List<Producto>());

            var json = await response.Content.ReadAsStringAsync();
            var lista = JsonSerializer.Deserialize<List<Producto>>(json, _jsonOptions);
            return View(lista);
        }

        // CREAR (Mostrar formulario): /Producto/Create
        public IActionResult Create()
        {
            return View();
        }

        // CREAR (Guardar): POST /Producto/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Producto producto)
        {
            if (!ModelState.IsValid) return View(producto);

            var response = await _http.PostAsJsonAsync("api/Productos", producto);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(producto);
        }

        // EDITAR (Mostrar formulario): /Producto/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _http.GetAsync($"api/Productos/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var producto = JsonSerializer.Deserialize<Producto>(json, _jsonOptions);
            return View(producto);
        }

        // EDITAR (Guardar cambios): POST /Producto/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Producto producto)
        {
            if (id != producto.IdProducto) return BadRequest();
            if (!ModelState.IsValid) return View(producto);

            var response = await _http.PutAsJsonAsync($"api/Productos/{id}", producto);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(producto);
        }

        // ELIMINAR (Mostrar confirmación): /Producto/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _http.GetAsync($"api/Productos/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var producto = JsonSerializer.Deserialize<Producto>(json, _jsonOptions);
            return View(producto);
        }

        // ELIMINAR (Confirmar): POST /Producto/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _http.DeleteAsync($"api/Productos/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}
