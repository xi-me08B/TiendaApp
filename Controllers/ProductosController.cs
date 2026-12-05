using Microsoft.AspNetCore.Mvc;
using LaEconomica.Data;

namespace LaEconomica.Controllers
{
    public class ProductosController : Controller
    {
        // GET: /Productos
        public IActionResult Index(string? categoria, string? buscar)
        {
            var productos = ProductoRepository.ObtenerTodos();

            if (!string.IsNullOrWhiteSpace(categoria))
            {
                productos = productos.Where(p => p.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                productos = productos.Where(p => p.Nombre.Contains(buscar, StringComparison.OrdinalIgnoreCase)
                    || p.Descripcion.Contains(buscar, StringComparison.OrdinalIgnoreCase));
            }

            ViewData["CategoriaSeleccionada"] = categoria;
            ViewData["Buscar"] = buscar;
            ViewData["Categorias"] = ProductoRepository.Categorias;
            return View(productos.ToList());
        }

        // GET: /Productos/Details/5
        public IActionResult Details(int id)
        {
            var producto = ProductoRepository.ObtenerPorId(id);
            if (producto == null)
            {
                return NotFound();
            }
            return View(producto);
        }

        // Ruta SEO-friendly solicitada en la actividad (Attribute Routing)
        // URL exacta: /promociones-del-mes/barrio-norte
        [Route("promociones-del-mes/barrio-norte")]
        [HttpGet]
        public IActionResult OfertasEspeciales()
        {
            var ofertas = ProductoRepository.ObtenerOfertas().ToList();
            return View(ofertas);
        }
    }
}
