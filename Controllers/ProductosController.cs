using LaEconomicaMVC.Interfaces;
using LaEconomicaMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace LaEconomicaMVC.Controllers;

public class ProductosController : Controller
{
    private readonly IProductoRepository _productoRepository;

    public ProductosController(IProductoRepository productoRepository)
    {
        _productoRepository = productoRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var productos = await _productoRepository.GetAllAsync();
        return View(productos);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Producto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Producto producto)
    {
        if (!ModelState.IsValid)
        {
            return View(producto);
        }

        producto.FechaRegistro = DateTime.UtcNow;
        await _productoRepository.AddAsync(producto);
        await _productoRepository.SaveChangesAsync();

        TempData["MensajeExito"] = "Producto registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
