using Microsoft.AspNetCore.Mvc;

namespace SafaWebSitesi.Controllers
{
    public class ProjelerimController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}