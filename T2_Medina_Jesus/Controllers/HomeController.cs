using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using T2_Medina_Jesus.Models;

namespace T2_Medina_Jesus.Controllers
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
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Alicorp()
        {
            return View();
        }

        public IActionResult Amazon()
        {
            return View();
        }

        public IActionResult DHL()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}