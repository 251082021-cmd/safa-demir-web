using Microsoft.AspNetCore.Mvc;

namespace SafaWebSitesi.Controllers
{
    public class IletisimController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // İleride detay sayfası yapmak istersen diye burası dursun
        public IActionResult Detay(int id)
        {
            return View();
        }
    }
}