using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GameShop.Models;

namespace GameShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Início";
            return View();
        }

        public IActionResult Sobre()
        {
            ViewData["Title"] = "Sobre Nós";
            return View();
        }

        [HttpGet]
        public IActionResult Contacto()
        {
            ViewData["Title"] = "Contacto";
            return View();
        }

        [HttpPost]
        public IActionResult Contacto(ContactoModel modelo)
        {
            ViewData["Title"] = "Contacto";

            if (ModelState.IsValid)
            {
                ViewBag.Enviado = true;
            }

            return View(modelo);
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}