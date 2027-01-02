using Electrodomesticos.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Electrodomesticos.MVC.Controllers
{
    public class ProductoController : Controller
    {
        private readonly HttpClient _http;

        public ProductoController(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("ApiElectrodomesticos");
        }

        public async Task<IActionResult> Index()
        {
            var response = await _http.GetAsync("api/Productos");
            if (!response.IsSuccessStatusCode)
                return View(new List<Producto>());

            var json = await response.Content.ReadAsStringAsync();
            var lista = JsonSerializer.Deserialize<List<Producto>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(lista);
        }
    }
}
