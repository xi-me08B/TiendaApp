using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LaEconomica.Models;
using LaEconomica.Data;

namespace LaEconomica.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewData["Destacados"] = ProductoRepository.ObtenerDestacados().ToList();
        ViewData["Categorias"] = ProductoRepository.Categorias;
        ViewData["Ofertas"] = ProductoRepository.ObtenerOfertas().Take(3).ToList();
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
