using Microsoft.AspNetCore.Mvc;

namespace SENIN_PROJE_ADIN.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // Yazıların detaylarını id parametresine göre açacak
        public IActionResult Detay(string id)
        {
            ViewBag.YaziId = id;
            return View();
        }
    }
}