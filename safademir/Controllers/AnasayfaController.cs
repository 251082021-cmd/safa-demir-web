using Microsoft.AspNetCore.Mvc;

namespace SafaWebSitesi.Controllers
{
    public class AnasayfaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}