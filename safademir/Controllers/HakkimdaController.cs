using Microsoft.AspNetCore.Mvc;

namespace SafaWebSitesi.Controllers
{
    public class HakkimdaController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Baslik = "Safa Kimdir?";
            return View();
        }
    }
}